using UnityEngine;

namespace Game.Pool
{
    public interface IPoolService
    {
        bool IsReady { get; }
        Transform Spawn(Transform prefab, Vector3 position = default, Quaternion rotation = default, Transform parent = null);
        Transform SpawnInPool(Transform prefab, Vector3 position = default, Quaternion rotation = default);
        T SpawnInPool<T>(Transform prefab, Vector3 position = default, Quaternion rotation = default) where T : Component;
        void Despawn(Transform instance);
        bool IsObjectInPool(Transform prefab);
        bool CreatePoolItem(
            Transform prefab,
            int preloadInstances,
            bool canInstantiateMore = true,
            int hardLimit = 0,
            bool logMessages = false,
            string categoryName = null);
    }
}
