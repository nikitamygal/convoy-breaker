using AYellowpaper.SerializedCollections;
using Game.Core.Loadouts;
using UnityEngine;

namespace Game.Configs
{
    [CreateAssetMenu(menuName = "Game/Configs/GameplayConfig", fileName = "GameplayConfig")]
    public class GameplayConfig : ScriptableObject
    {
        [Header("Reactor")]
        [SerializeField, Min(1)] private int _reactorMaxHealth = 1000;
        [SerializeField, Min(0)] private int _reactorStartingHealth = 1000;

        public int ReactorMaxHealth => _reactorMaxHealth;
        public int ReactorStartingHealth => _reactorStartingHealth;

        [Header("Delays")]
        public float WinDelay = 2.5f;
        public float LoseDelay = 2.0f;

        [Header("Default Loadout")]
        public SerializedDictionary<LoadoutSlotType, ItemSettingsConfig> DefaultLoadout = new();

        private void OnValidate()
        {
            _reactorMaxHealth = Mathf.Max(1, _reactorMaxHealth);
            _reactorStartingHealth = Mathf.Clamp(_reactorStartingHealth, 0, _reactorMaxHealth);
            WinDelay = Mathf.Max(0f, WinDelay);
            LoseDelay = Mathf.Max(0f, LoseDelay);
        }
    }
}
