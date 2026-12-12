using System;
using System.Collections;
using System.Collections.Generic;
using DamageNumbersPro;
using DarkTonic.CoreGameKit;
using Game.Pool;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using VContainer;

namespace Game.Gameplay
{
    [DisallowMultipleComponent]
    public class Health : MonoBehaviour, IPoolSpawnHandler
    {
        [Header("Settings")]
        [SerializeField, Min(0f)] private float _healthInitial = 100f;
        [FormerlySerializedAs("_maximum")]
        [SerializeField, Min(0f)] private float _healthMax = 100f;
        [SerializeField] private bool _feedbackIsProportionalToDamage = true;
        [SerializeField] private bool _resetHealthOnEnable = true;

        [Header("Death Settings")]
        [SerializeField] private bool _disableModelOnDeath;
        [MMCondition("_disableModelOnDeath", true)]
        [SerializeField] private Transform _model;
        [SerializeField] private bool _destroyOnDeath = true;
        [SerializeField, Min(0f)] private float _delayBeforeDestruction;
        [SerializeField] private bool _disableColliderOnDeath = true;
        [SerializeField] private bool _changeLayerOnDeath;
        [MMCondition("_changeLayerOnDeath", true)]
        [SerializeField] private MMLayer _layerOnDeath;

        [Header("Bindings")]
        [SerializeField] private bool _showHealthBarOnDamage;
        [SerializeField] private bool _showDamageNumber = true;
        [ShowIf(nameof(_showDamageNumber))]
        [SerializeField] private DamageNumber _damageNumber;
        [ShowIf(nameof(_showDamageNumber))]
        [SerializeField] private Transform _damageNumberSpawnPoint;

        [Header("Feedbacks")]
        [SerializeField] private MMFeedbacks _onDamageFeedbacks;
        [FormerlySerializedAs("_onDestroyFeedbacks")]
        [SerializeField] private MMFeedbacks _onDeathFeedbacks;

        private MMHealthBar _healthBar;
        private int _originalLayer;
        private Collider[] _colliders;
        private Collider2D[] _colliders2D;
        private bool[] _collidersOriginalEnabled;
        private bool[] _colliders2DOriginalEnabled;
        private Dictionary<object, float> _invincibilityBySource;
        private bool _initialized;
        private bool _deathStarted;
        private bool _deathCompleted;
        private bool _modelHidden;
        private int _lifeVersion;
        private IPoolService _poolService;
        private bool _spawnedFromPool;

        public event Action<float, float> HealthChanged;
        public event Action OnRevive;
        public event Action OnDamage;
        public event Action OnDeath;
        public event Action OnDeathCompleted;

        [ShowInInspector, ReadOnly] public float CurrentHealth { get; private set; }
        [ShowInInspector, ReadOnly] public bool Invulnerable { get; private set; }
        public float HealthInitial => _healthInitial;
        public float HealthMax => _healthMax;
        public bool IsAlive => CurrentHealth > 0f;
        public int ReviveCount { get; private set; }

        [Inject]
        private void Construct(IPoolService poolService) => _poolService = poolService;

        private void Awake() => CacheComponents();

        private void CacheComponents()
        {
            if (_initialized) return;

            _initialized = true;
            _originalLayer = gameObject.layer;
            _healthBar = GetComponent<MMHealthBar>();
            _healthMax = ValidMaximum(_healthMax);
            _healthInitial = ClampHealth(_healthInitial);
            CurrentHealth = _healthInitial;
            _deathStarted = !IsAlive;

            if (_disableColliderOnDeath)
            {
                _colliders = GetComponents<Collider>();
                _colliders2D = GetComponents<Collider2D>();
                _collidersOriginalEnabled = Array.ConvertAll(_colliders, collider => collider.enabled);
                _colliders2DOriginalEnabled = Array.ConvertAll(_colliders2D, collider => collider.enabled);
            }
        }

        private void OnEnable()
        {
            if (_resetHealthOnEnable)
                ReviveHealth();
            else
                ResetHealthBar();
        }

        private void OnDisable() => CancelInvoke(nameof(CompleteDeath));

        public void Initialize(float maximum, float startingHealth)
        {
            CacheComponents();
            _healthMax = ValidMaximum(maximum);
            _healthInitial = ClampHealth(startingHealth);
            ResetHealth(_healthInitial, false);
        }

        public void SetMaxHealth(float newValue, bool preserveCurrentHealth = false)
        {
            CacheComponents();
            float previousMaximum = _healthMax;
            _healthMax = ValidMaximum(newValue);
            _healthInitial = ClampHealth(_healthInitial);
            float newHealth = preserveCurrentHealth ? ClampHealth(CurrentHealth) : _healthMax;
            if (newHealth != CurrentHealth)
            {
                SetHealth(newHealth);
            }
            else if (_healthMax != previousMaximum)
            {
                NotifyHealthChanged(false);
            }
        }

        public void SetHealth(float newValue)
        {
            CacheComponents();
            if (!float.IsFinite(newValue)) return;

            float health = ClampHealth(newValue);
            if (health == CurrentHealth) return;

            if (health == 0f)
                Death();
            else if (_deathStarted)
                ResetHealth(health, true);
            else
            {
                CurrentHealth = health;
                NotifyHealthChanged(false);
            }
        }

        private static float ValidMaximum(float value) => float.IsFinite(value) ? Mathf.Max(0f, value) : 0f;

        private float ClampHealth(float value) =>
            float.IsFinite(value) ? Mathf.Clamp(value, 0f, _healthMax) : 0f;

        public virtual void UpdateHealthBar(bool show)
        {
            float range = _healthMax > 0f ? _healthMax : 1f;
            if (_healthBar != null && _healthBar.isActiveAndEnabled)
            {
                _healthBar.UpdateBar(CurrentHealth, 0f, range, show && IsAlive);
                if (!IsAlive)
                    _healthBar.ShowBar(false);
                else if (_showHealthBarOnDamage)
                    _healthBar.ShowBar(CurrentHealth < _healthMax);
            }
        }

        public void ShowHealthBarOnDamage()
        {
            if (IsAlive)
                UpdateHealthBar(true);
        }

        private void ResetHealthBar()
        {
            if (_healthBar != null && _healthBar.isActiveAndEnabled)
            {
                if (_showHealthBarOnDamage)
                    _healthBar.AlwaysVisible = true;
                _healthBar.Initialization();
            }

            UpdateHealthBar(false);
        }

        private void NotifyHealthChanged(bool showBar)
        {
            UpdateHealthBar(showBar);
            HealthChanged?.Invoke(CurrentHealth, _healthMax);
        }

        public virtual bool CanTakeDamageThisFrame() =>
            isActiveAndEnabled && IsAlive && !Invulnerable;

        public bool CanTakeDamageFrom(object source)
        {
            if (!CanTakeDamageThisFrame()) return false;
            if (source == null || _invincibilityBySource == null ||
                !_invincibilityBySource.TryGetValue(source, out float until)) return true;

            if (Time.time < until) return false;

            _invincibilityBySource.Remove(source);
            return true;
        }

        public void Damage(float damage, float invincibilityDuration = 0f, object source = null)
        {
            if (!float.IsFinite(damage) || damage <= 0f || !CanTakeDamageFrom(source)) return;

            int lifeVersion = _lifeVersion;
            float appliedDamage = Mathf.Min(damage, CurrentHealth);
            CurrentHealth -= appliedDamage;
            bool lethal = !IsAlive;
            if (lethal)
                BeginDeath();
            else if (source != null && float.IsFinite(invincibilityDuration) && invincibilityDuration > 0f)
            {
                _invincibilityBySource ??= new Dictionary<object, float>();
                _invincibilityBySource[source] = Time.time + invincibilityDuration;
            }

            SpawnDamageNumber(appliedDamage);
            _onDamageFeedbacks?.PlayFeedbacks(transform.position, _feedbackIsProportionalToDamage ? appliedDamage : 1f);
            NotifyHealthChanged(true);
            if (lifeVersion != _lifeVersion) return;

            OnDamage?.Invoke();
            if (lethal && lifeVersion == _lifeVersion)
                PublishDeath(lifeVersion);
        }

        public void Death()
        {
            CacheComponents();
            if (_deathStarted) return;

            int lifeVersion = _lifeVersion;
            BeginDeath();
            NotifyHealthChanged(true);
            if (lifeVersion == _lifeVersion)
                PublishDeath(lifeVersion);
        }

        private void BeginDeath()
        {
            _deathStarted = true;
            CurrentHealth = 0f;
            if (_disableColliderOnDeath)
                SetCollidersForLife(false);
            if (_changeLayerOnDeath && _layerOnDeath != null)
                gameObject.layer = _layerOnDeath.LayerIndex;
        }

        private void PublishDeath(int lifeVersion)
        {
            _onDeathFeedbacks?.PlayFeedbacks(transform.position);
            if (_disableModelOnDeath && _model != null && _model != transform && _model.gameObject.activeSelf)
            {
                _modelHidden = true;
                _model.gameObject.SetActive(false);
            }

            OnDeath?.Invoke();
            if (lifeVersion != _lifeVersion) return;

            if (_destroyOnDeath && _delayBeforeDestruction > 0f && gameObject.activeInHierarchy)
                Invoke(nameof(CompleteDeath), _delayBeforeDestruction);
            else
                CompleteDeath();
        }

        private void CompleteDeath()
        {
            if (!_deathStarted || _deathCompleted) return;

            int lifeVersion = _lifeVersion;
            _deathCompleted = true;
            OnDeathCompleted?.Invoke();
            if (!_destroyOnDeath || lifeVersion != _lifeVersion) return;

            if (_spawnedFromPool && _poolService != null && _poolService.IsReady &&
                TryGetPoolRoot(out Transform poolRoot))
                _poolService.Despawn(poolRoot);
            else
                gameObject.SetActive(false);
        }

        private bool TryGetPoolRoot(out Transform poolRoot)
        {
            var poolable = GetComponentInParent<PoolableInfo>();
            poolRoot = poolable != null ? poolable.transform : null;
            return poolRoot != null;
        }

        public void ReviveHealth()
        {
            CacheComponents();
            ResetHealth(_healthInitial, true);
        }

        private void ResetHealth(float value, bool notifyRevive)
        {
            _lifeVersion++;
            CancelInvoke(nameof(CompleteDeath));
            _invincibilityBySource?.Clear();
            Invulnerable = false;
            _deathCompleted = false;
            CurrentHealth = value;
            _deathStarted = !IsAlive;
            gameObject.layer = _originalLayer;
            if (_disableColliderOnDeath)
                SetCollidersForLife(IsAlive);
            if (_modelHidden && _model != null && IsAlive)
            {
                _modelHidden = false;
                _model.gameObject.SetActive(true);
            }

            if (_onDamageFeedbacks != null && _onDamageFeedbacks.IsPlaying)
                _onDamageFeedbacks.StopFeedbacks();
            if (_onDeathFeedbacks != null && _onDeathFeedbacks.IsPlaying)
                _onDeathFeedbacks.StopFeedbacks();
            if (notifyRevive && IsAlive)
                ReviveCount++;
            ResetHealthBar();
            HealthChanged?.Invoke(CurrentHealth, _healthMax);
            if (notifyRevive && IsAlive)
                OnRevive?.Invoke();
        }

        private void SetCollidersForLife(bool alive)
        {
            for (int i = 0; i < _colliders.Length; i++)
                if (_colliders[i] != null)
                    _colliders[i].enabled = alive && _collidersOriginalEnabled[i];

            for (int i = 0; i < _colliders2D.Length; i++)
                if (_colliders2D[i] != null)
                    _colliders2D[i].enabled = alive && _colliders2DOriginalEnabled[i];
        }

        void IPoolSpawnHandler.OnSpawnedFromPool() => _spawnedFromPool = true;

        void IPoolSpawnHandler.OnDespawnedToPool()
        {
            _spawnedFromPool = false;
            CancelInvoke(nameof(CompleteDeath));
        }

        public virtual void DamageDisabled() => Invulnerable = true;

        public virtual void DamageEnabled() => Invulnerable = false;

        public virtual IEnumerator DamageEnabled(float delay)
        {
            int lifeVersion = _lifeVersion;
            yield return new WaitForSeconds(delay);
            if (lifeVersion == _lifeVersion)
                DamageEnabled();
        }

        protected virtual void SpawnDamageNumber(float value)
        {
            if (!_showDamageNumber || _damageNumber == null) return;

            Transform point = _damageNumberSpawnPoint != null ? _damageNumberSpawnPoint : transform;
            _damageNumber.Spawn(point.position, value, point);
        }
    }
}
