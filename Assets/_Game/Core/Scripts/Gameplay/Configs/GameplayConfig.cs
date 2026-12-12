using AYellowpaper.SerializedCollections;
using Game.Core.Enums;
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

        [Header("Convoy")]
        [SerializeField, Min(1)] private int _unitHealth = 12;
        [SerializeField, Min(1)] private int _weakHealth = 4;
        [SerializeField, Min(1)] private int _explosionDamage = 6;
        [SerializeField, Min(0.01f)] private float _convoySpeed = 0.62f;
        [SerializeField, Min(0.01f)] private float _convoySpacing = 1.1f;

        public int UnitHealth => _unitHealth;
        public int WeakHealth => _weakHealth;
        public int ExplosionDamage => _explosionDamage;
        public float ConvoySpeed => _convoySpeed;
        public float ConvoySpacing => _convoySpacing;

        [Header("Turret")]
        [SerializeField, Min(0.01f)] private float _fireRate = 2.5f;
        [SerializeField, Min(0.01f)] private float _projectileSpeed = 18f;
        [SerializeField, Min(1)] private int _projectileDamage = 1;
        [SerializeField, Min(0.01f)] private float _projectileLifetime = 3f;
        [SerializeField, Min(0f)] private float _aimDeadZone = 0.25f;
        [SerializeField, Min(0.01f)] private float _aimSharpness = 30f;

        public float FireRate => _fireRate;
        public float ProjectileSpeed => _projectileSpeed;
        public int ProjectileDamage => _projectileDamage;
        public float ProjectileLifetime => _projectileLifetime;
        public float AimDeadZone => _aimDeadZone;
        public float AimSharpness => _aimSharpness;

        [Header("Delays")]
        public float WinDelay = 2.5f;
        public float LoseDelay = 2.0f;

        [Header("Default Loadout")]
        public SerializedDictionary<ItemType, ItemSettingsConfig> DefaultLoadout = new();

        private void OnValidate()
        {
            _reactorMaxHealth = Mathf.Max(1, _reactorMaxHealth);
            _reactorStartingHealth = Mathf.Clamp(_reactorStartingHealth, 0, _reactorMaxHealth);
            WinDelay = Mathf.Max(0f, WinDelay);
            LoseDelay = Mathf.Max(0f, LoseDelay);
        }
    }
}
