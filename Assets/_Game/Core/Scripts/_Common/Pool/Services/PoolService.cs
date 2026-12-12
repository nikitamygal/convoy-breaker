using System;
using System.Collections.Generic;
using DarkTonic.CoreGameKit;
using Game.DI;
using UnityEngine;
using VContainer;

namespace Game.Pool
{
    public readonly struct PoolPreloadData
    {
        public readonly int PreloadInstances;
        public readonly string CategoryName;

        public PoolPreloadData(int preloadInstances, string categoryName)
        {
            PreloadInstances = preloadInstances;
            CategoryName = categoryName;
        }
    }

    public sealed class PoolService : IPoolService
    {
        private readonly struct ComponentCacheKey : IEquatable<ComponentCacheKey>
        {
            private readonly EntityId _entityId;
            private readonly Type _type;

            public ComponentCacheKey(EntityId entityId, Type type)
            {
                _entityId = entityId;
                _type = type;
            }

            public bool Equals(ComponentCacheKey other)
            {
                return _entityId.Equals(other._entityId) && _type == other._type;
            }

            public override bool Equals(object obj)
            {
                return obj is ComponentCacheKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(_entityId, _type);
            }
        }

        private readonly IObjectResolver _resolver;
        private readonly Dictionary<EntityId, IPoolSpawnHandler[]> _spawnHandlersByEntityId = new();
        private readonly Dictionary<EntityId, IPoolWarmUpHandler[]> _warmUpHandlersByEntityId = new();
        private readonly Dictionary<ComponentCacheKey, Component> _componentsByEntityIdAndType = new();
        private readonly HashSet<string> _warmedPoolItemNames = new();
        private readonly List<Transform> _warmUpSpawnBuffer = new();

        public bool IsReady => PoolBoss.IsReady;

        public PoolService(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public Transform Spawn(
            Transform prefab,
            Vector3 position = default,
            Quaternion rotation = default,
            Transform parent = null)
        {
            if (!IsReady)
                return null;

            Transform instance = PoolBoss.Spawn(prefab, position, rotation, parent);
            HandleSpawn(instance);
            return instance;
        }

        public Transform SpawnInPool(
            Transform prefab,
            Vector3 position = default,
            Quaternion rotation = default)
        {
            if (!IsReady)
                return null;

            Transform instance = PoolBoss.SpawnInPool(prefab, position, rotation);
            HandleSpawn(instance);
            return instance;
        }

        public T SpawnInPool<T>(
            Transform prefab,
            Vector3 position = default,
            Quaternion rotation = default) where T : Component
        {
            Transform instance = SpawnInPool(prefab, position, rotation);
            if (instance == null)
                return null;

            T component = GetCachedComponent<T>(instance);
            if (component != null)
                return component;

            Debug.LogWarning($"[Pool] Spawned {instance.name}, but component {typeof(T).Name} was not found.");
            Despawn(instance);
            return null;
        }

        public void Despawn(Transform instance)
        {
            if (instance == null || !IsReady)
                return;

            if (!instance.gameObject.scene.IsValid())
            {
                Debug.LogError($"[Pool] Cannot despawn prefab asset '{instance.name}'. Pass a spawned scene instance instead.");
                return;
            }

            HandleDespawn(instance);
            PoolBoss.Despawn(instance);
        }

        public bool IsObjectInPool(Transform prefab)
        {
            if (prefab == null || !IsReady)
                return false;

            string poolItemName = PoolBoss.GetPrefabName(prefab);
            return PoolBoss.PoolItemInfoByName(poolItemName) != null;
        }

        public bool CreatePoolItem(
            Transform prefab,
            int preloadInstances,
            bool canInstantiateMore = true,
            int hardLimit = 0,
            bool logMessages = false,
            string categoryName = null)
        {
            if (prefab == null)
                return false;

            if (!IsReady)
            {
                Debug.LogWarning($"[Pool] Cannot create pool item for {prefab.name}: PoolBoss is not ready.");
                return false;
            }

            string poolItemName = PoolBoss.GetPrefabName(prefab);
            if (PoolBoss.PoolItemInfoByName(poolItemName) != null)
            {
                WarmUpPoolItemInstances(prefab, poolItemName, preloadInstances);
                return false;
            }

            int preloadCount = Mathf.Max(0, preloadInstances);
            int itemHardLimit = hardLimit > 0
                ? hardLimit
                : preloadCount * 2;

            PoolBoss.CreateNewPoolItem(
                prefab,
                preloadCount,
                canInstantiateMore,
                itemHardLimit,
                logMessages,
                categoryName,
                PoolBoss.PrefabSource.Prefab,
#if ADDRESSABLES_ENABLED
                prefabAddressable: null,
#endif
                allowRecycle: false);

            WarmUpPoolItem(poolItemName);

            return true;
        }

        private void WarmUpPoolItemInstances(Transform prefab, string poolItemName, int preloadInstances)
        {
            int targetCount = Mathf.Max(0, preloadInstances);
            PoolBoss.PoolItemInstanceList poolItemInfo = PoolBoss.PoolItemInfoByName(poolItemName);
            if (prefab == null || poolItemInfo == null)
                return;

            int totalCount = GetPoolItemInstanceCount(poolItemInfo);
            if (totalCount >= targetCount)
            {
                WarmUpPoolItemIfNeeded(poolItemName);
                return;
            }

            if (poolItemInfo.ItemHardLimit.HasValue && poolItemInfo.ItemHardLimit.Value < targetCount)
                poolItemInfo.ItemHardLimit = Mathf.Max(targetCount, targetCount * 2);

            int temporarySpawnCount = Mathf.Max(0, targetCount - poolItemInfo.SpawnedClones.Count);
            _warmUpSpawnBuffer.Clear();

            for (int i = 0; i < temporarySpawnCount; i++)
            {
                Transform instance = PoolBoss.SpawnInPool(prefab, Vector3.zero, prefab.rotation);
                if (instance == null)
                    break;

                HandleSpawn(instance);
                _warmUpSpawnBuffer.Add(instance);

                poolItemInfo = PoolBoss.PoolItemInfoByName(poolItemName);
                if (poolItemInfo == null || GetPoolItemInstanceCount(poolItemInfo) >= targetCount)
                    break;
            }

            for (int i = 0; i < _warmUpSpawnBuffer.Count; i++)
            {
                Despawn(_warmUpSpawnBuffer[i]);
            }

            _warmUpSpawnBuffer.Clear();
            WarmUpPoolItem(poolItemName);
        }

        private static int GetPoolItemInstanceCount(PoolBoss.PoolItemInstanceList poolItemInfo)
        {
            if (poolItemInfo == null)
                return 0;

            int spawnedCount = poolItemInfo.SpawnedClones != null ? poolItemInfo.SpawnedClones.Count : 0;
            int despawnedCount = poolItemInfo.DespawnedClones != null ? poolItemInfo.DespawnedClones.Count : 0;
            return spawnedCount + despawnedCount;
        }

        private void HandleSpawn(Transform instance)
        {
            if (instance == null)
                return;

            InjectIfNeeded(instance);
            NotifySpawn(instance);
        }

        private void HandleDespawn(Transform instance)
        {
            if (instance == null)
                return;

            NotifyDespawn(instance);
        }

        private void WarmUpPoolItem(string poolItemName)
        {
            PoolBoss.PoolItemInstanceList poolItemInfo = PoolBoss.PoolItemInfoByName(poolItemName);
            if (poolItemInfo == null)
                return;

            WarmUpInstances(poolItemInfo.DespawnedClones);
            WarmUpInstances(poolItemInfo.SpawnedClones);
            _warmedPoolItemNames.Add(poolItemName);
        }

        private void WarmUpPoolItemIfNeeded(string poolItemName)
        {
            if (_warmedPoolItemNames.Contains(poolItemName))
                return;

            WarmUpPoolItem(poolItemName);
        }

        private void WarmUpInstances(List<Transform> instances)
        {
            if (instances == null)
                return;

            for (int i = 0; i < instances.Count; i++)
            {
                WarmUpInstance(instances[i]);
            }
        }

        private void WarmUpInstance(Transform instance)
        {
            if (instance == null)
                return;

            InjectIfNeeded(instance);
            CacheSpawnHandlers(instance);
            NotifyWarmUp(instance);
        }

        private void InjectIfNeeded(Transform instance)
        {
            var marker = instance.GetComponent<InjectedMarker>();
            if (marker == null)
                marker = instance.gameObject.AddComponent<InjectedMarker>();

            if (marker.IsInjected)
                return;

            _resolver.InjectAndInitialize(instance.gameObject);
            marker.IsInjected = true;
        }

        private void NotifySpawn(Transform instance)
        {
            IPoolSpawnHandler[] handlers = GetSpawnHandlers(instance);

            for (int i = 0; i < handlers.Length; i++)
            {
                handlers[i].OnSpawnedFromPool();
            }
        }

        private void NotifyDespawn(Transform instance)
        {
            IPoolSpawnHandler[] handlers = GetSpawnHandlers(instance);

            for (int i = 0; i < handlers.Length; i++)
            {
                handlers[i].OnDespawnedToPool();
            }
        }

        private void CacheSpawnHandlers(Transform instance)
        {
            _ = GetSpawnHandlers(instance);
        }

        private void NotifyWarmUp(Transform instance)
        {
            IPoolWarmUpHandler[] handlers = GetWarmUpHandlers(instance);

            for (int i = 0; i < handlers.Length; i++)
            {
                handlers[i].OnWarmedInPool();
            }
        }

        private IPoolSpawnHandler[] GetSpawnHandlers(Transform instance)
        {
            EntityId entityId = instance.GetEntityId();
            if (_spawnHandlersByEntityId.TryGetValue(entityId, out IPoolSpawnHandler[] handlers))
                return handlers;

            handlers = instance.GetComponentsInChildren<IPoolSpawnHandler>(true);
            _spawnHandlersByEntityId.Add(entityId, handlers);
            return handlers;
        }

        private IPoolWarmUpHandler[] GetWarmUpHandlers(Transform instance)
        {
            EntityId entityId = instance.GetEntityId();
            if (_warmUpHandlersByEntityId.TryGetValue(entityId, out IPoolWarmUpHandler[] handlers))
                return handlers;

            handlers = instance.GetComponentsInChildren<IPoolWarmUpHandler>(true);
            _warmUpHandlersByEntityId.Add(entityId, handlers);
            return handlers;
        }

        private T GetCachedComponent<T>(Transform instance) where T : Component
        {
            var key = new ComponentCacheKey(instance.GetEntityId(), typeof(T));
            if (_componentsByEntityIdAndType.TryGetValue(key, out Component cachedComponent))
                return cachedComponent as T;

            T component = instance.GetComponent<T>();
            _componentsByEntityIdAndType.Add(key, component);
            return component;
        }
    }
}
