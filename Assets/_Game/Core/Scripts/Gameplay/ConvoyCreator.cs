using System;
using Dreamteck.Splines;
using Game.Configs;
using UnityEngine;

namespace Game.Gameplay
{
    public sealed class ConvoyCreator : MonoBehaviour
    {
        [SerializeField] private EnemyUnit _prefab;
        private EnemyUnit[] _units = Array.Empty<EnemyUnit>();
        private Health _reactor;
        private int _explosionDamage;
        private bool _running;

        public event Action<GameStates> Finished;
        public event Action<int> Created;
        public event Action<EnemyUnit> UnitKilled;

        public void CreateConvoy(SplineComputer road, GameplayConfig config, Health reactor)
        {
            foreach (var previous in _units)
            {
                previous.Killed -= OnKilled;
                previous.Arrived -= OnArrived;
                previous.gameObject.SetActive(false);
                Destroy(previous.gameObject);
            }

            _reactor = reactor;
            _units = new EnemyUnit[8];
            _running = true;
            _explosionDamage = config.ExplosionDamage;
            int weak = UnityEngine.Random.Range(1, _units.Length - 1);
            float spacing = Mathf.Min(config.ConvoySpacing, road.CalculateLength() / _units.Length);
            for (int i = 0; i < _units.Length; i++)
            {
                var unit = Instantiate(_prefab, transform);
                _units[i] = unit;
                bool isWeak = i == weak;
                unit.Initialize(road, (_units.Length - 1 - i) * spacing, config.ConvoySpeed,
                    i, isWeak, isWeak ? config.WeakHealth : config.UnitHealth);
                unit.Killed += OnKilled;
                unit.Arrived += OnArrived;
            }
            Created?.Invoke(_units.Length);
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
                if (unit.Health.Current > 0)
                    return false;
            }
            return true;
        }

        private void DamageNeighbor(int index)
        {
            if (index >= 0 && index < _units.Length)
                _units[index].Health.TakeDamage(_explosionDamage);
        }

        private void OnArrived(EnemyUnit unit)
        {
            if (!_running || unit.Health.Current == 0) return;
            unit.DamageDealer.DealDamage(_reactor);
            Finish(GameStates.Lose);
        }

        private void Finish(GameStates outcome)
        {
            _running = false;
            foreach (var unit in _units)
                unit.Stop();
            Finished?.Invoke(outcome);
        }
    }
}
