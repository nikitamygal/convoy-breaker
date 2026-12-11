using Game.Configs;
using Game.Events;
using Game.Events.Gameplay;
using UnityEngine;
using VContainer;

namespace Game.Gameplay
{
    [RequireComponent(typeof(Health))]
    public sealed class Reactor : MonoBehaviour
    {
        private IEventBus _eventBus;
        public Health Health { get; private set; }

        [Inject]
        private void Construct(IEventBus eventBus, GameplayConfig config)
        {
            _eventBus = eventBus;
            Health = GetComponent<Health>();
            Health.HealthChanged += OnHealthChanged;
            Health.Initialize(config.ReactorMaxHealth, config.ReactorStartingHealth);
        }

        private void OnHealthChanged(int current, int maximum)
        {
            _eventBus.Trigger(new ReactorHealthChanged(current, maximum));
        }

        private void OnDestroy()
        {
            if (Health != null)
                Health.HealthChanged -= OnHealthChanged;
        }
    }
}
