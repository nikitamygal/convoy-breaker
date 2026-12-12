using Game.Configs;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace Game.Gameplay
{
    [RequireComponent(typeof(DamageDealer))]
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField, Min(0.001f)] private float _radius = 0.06f;
        [SerializeField] private LayerMask _hitMask = ~0;

        [Header("Feedbacks")]
        [SerializeField] private MMFeedbacks _impactFeedback;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[32];
        private DamageDealer _damageDealer;
        private IGameplayService _gameplay;
        private Vector2 _direction;
        private float _speed;
        private float _remaining;
        private bool _flying;

        private void Awake() => _damageDealer = GetComponent<DamageDealer>();

        public void Launch(Vector3 position, Quaternion rotation, GameplayConfig config, IGameplayService gameplay)
        {
            _impactFeedback?.StopFeedbacks();
            transform.SetPositionAndRotation(position, rotation);
            _gameplay = gameplay;
            _direction = rotation * Vector3.up;
            _speed = Mathf.Max(0.01f, config.ProjectileSpeed);
            _remaining = Mathf.Max(0.01f, config.ProjectileLifetime);
            if (_damageDealer == null) _damageDealer = GetComponent<DamageDealer>();
            _damageDealer.Configure(config.ProjectileDamage);
            _flying = true;
            gameObject.SetActive(true);
        }

        private void FixedUpdate()
        {
            if (!_flying) return;
            if (_gameplay.GameState.CurrentState != GameStates.Play)
            {
                ReturnToPool();
                return;
            }
            float step = Mathf.Min(Time.fixedDeltaTime, _remaining);
            float distance = _speed * step;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = _hitMask, useTriggers = true };
            int count = Physics2D.CircleCast(transform.position, _radius, _direction, filter, _hits, distance);
            Health target = null;
            float nearest = float.PositiveInfinity;
            Vector2 impact = default;
            for (int i = 0; i < count; i++)
            {
                var enemy = _hits[i].collider.GetComponentInParent<EnemyUnit>();
                if (enemy == null || !enemy.Health.CanTakeDamageThisFrame() ||
                    _hits[i].distance >= nearest) continue;
                target = enemy.Health;
                nearest = _hits[i].distance;
                impact = _hits[i].point;
            }
            if (target != null)
            {
                _flying = false;
                _damageDealer.DealDamage(target);
                _impactFeedback?.PlayFeedbacks(impact);
                ReturnToPool();
                return;
            }
            transform.position += (Vector3)(_direction * distance);
            _remaining -= step;
            if (_remaining <= 0f) ReturnToPool();
        }

        public void ReturnToPool(bool stopFeedback = false)
        {
            _flying = false;
            _gameplay = null;
            if (stopFeedback) _impactFeedback?.StopFeedbacks();
            gameObject.SetActive(false);
        }

        private void OnDisable() => _flying = false;
    }
}
