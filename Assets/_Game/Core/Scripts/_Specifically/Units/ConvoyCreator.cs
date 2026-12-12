using System;
using Dreamteck.Splines;
using Game.Configs;
using Game.Pool;
using UnityEngine;
using VContainer;

namespace Game.Gameplay
{
    public sealed class ConvoyCreator : MonoBehaviour
    {
        [SerializeField] private EnemyUnit _prefab;
        private EnemyUnit[] _units = Array.Empty<EnemyUnit>();
        private IPoolService _poolService;
        private Health _reactor;
        private int _explosionDamage;
        private bool _running;

        public event Action<GameStates> Finished;
        public event Action<int> Created;
        public event Action<EnemyUnit> UnitKilled;

        [Inject]
        private void Construct(IPoolService poolService) => _poolService = poolService;

        public void CreateConvoy(SplineComputer road, GameplayConfig config, Health reactor)
        {
            ReleaseConvoy();
            _units = new EnemyUnit[8];
            _explosionDamage = config.ExplosionDamage;
            int weak = UnityEngine.Random.Range(1, _units.Length - 1);
            float spacing = Mathf.Min(config.ConvoySpacing, road.CalculateLength() / _units.Length);
            for (int i = 0; i < _units.Length; i++)
            {
                var unit = _poolService.SpawnInPool<EnemyUnit>(_prefab.transform, transform.position, _prefab.transform.rotation);
                if (unit == null)
                {
                    ReleaseConvoy();
                    throw new InvalidOperationException($"Could not spawn {_prefab.name} from PoolBoss for the convoy.");
                }

                bool isWeak = i == weak;
                unit.Initialize(road, (_units.Length - 1 - i) * spacing, config.ConvoySpeed,
                    i, isWeak, isWeak ? config.WeakHealth : config.UnitHealth);
                _units[i] = unit;
                unit.Killed += OnKilled;
                unit.Arrived += OnArrived;
                unit.ReturnedToPool += OnReturnedToPool;
            }

            _reactor = reactor;
            _reactor.OnDeath += OnReactorDeath;
            _running = true;
            Created?.Invoke(_units.Length);
            if (!_reactor.IsAlive)
                Finish(GameStates.Lose);
        }

        private void ReleaseConvoy()
        {
            _running = false;
            if (_reactor != null)
                _reactor.OnDeath -= OnReactorDeath;
            _reactor = null;

            foreach (var unit in _units)
            {
                if (unit == null) continue;
                OnReturnedToPool(unit);
                _poolService.Despawn(unit.transform);
            }
        }

        private void OnReturnedToPool(EnemyUnit unit)
        {
            _units[unit.OriginalIndex] = null;
            unit.Killed -= OnKilled;
            unit.Arrived -= OnArrived;
            unit.ReturnedToPool -= OnReturnedToPool;
        }

        private void OnKilled(EnemyUnit unit)
        {
            if (!_running) return;
            UnitKilled?.Invoke(unit);
            if (unit.IsWeak)
            {
                DamageNeighbor(unit.OriginalIndex - 1);
                DamageNeighbor(unit.OriginalIndex + 1);
            }
            if (_running && AllUnitsDestroyed())
                Finish(GameStates.Win);
        }

        private bool AllUnitsDestroyed()
        {
            foreach (var unit in _units)
            {
                if (unit != null && unit.Health.IsAlive)
                    return false;
            }
            return true;
        }

        private void DamageNeighbor(int index)
        {
            if (index >= 0 && index < _units.Length && _units[index] != null)
                _units[index].Health.Damage(_explosionDamage);
        }

        private void OnArrived(EnemyUnit unit)
        {
            if (unit.Health.IsAlive)
                Finish(GameStates.Lose, unit);
        }

        private void OnReactorDeath() => Finish(GameStates.Lose);

        private void Finish(GameStates outcome, EnemyUnit arrivingUnit = null)
        {
            if (!_running) return;

            _running = false;
            if (arrivingUnit != null)
                arrivingUnit.DamageDealer.DealDamage(_reactor);

            _reactor.DamageDisabled();
            foreach (var unit in _units)
                if (unit != null)
                    unit.Stop();
            Finished?.Invoke(outcome);
        }

        private void OnDestroy() => ReleaseConvoy();
    }
}
