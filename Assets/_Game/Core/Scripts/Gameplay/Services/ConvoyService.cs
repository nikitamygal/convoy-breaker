using System;
using VContainer.Unity;

namespace Game.Gameplay
{
    public sealed class ConvoyService : IInitializable, IDisposable
    {
        private readonly ConvoyCreator _creator;

        public int KilledCount { get; private set; }
        public int TotalCount { get; private set; }

        public event Action<int, int> KillCountChanged;

        public ConvoyService(ConvoyCreator creator)
        {
            _creator = creator;
        }

        public void Initialize()
        {
            _creator.Created += OnCreated;
            _creator.UnitKilled += OnUnitKilled;
        }

        private void OnCreated(int total)
        {
            TotalCount = total;
            KilledCount = 0;
            KillCountChanged?.Invoke(KilledCount, TotalCount);
        }

        private void OnUnitKilled(EnemyUnit unit)
        {
            KilledCount++;
            KillCountChanged?.Invoke(KilledCount, TotalCount);
        }

        public void Dispose()
        {
            _creator.Created -= OnCreated;
            _creator.UnitKilled -= OnUnitKilled;
        }
    }
}
