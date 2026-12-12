using System;
using Dreamteck.Splines;
using Game.Pool;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace Game.Gameplay
{
    [RequireComponent(typeof(SplineFollower), typeof(CircleCollider2D))]
    public sealed class EnemyUnit : Unit, IPoolSpawnHandler
    {
        [Header("Bindings")]
        [SerializeField] private GameObject _view;
        [SerializeField] private DirectionalSprite _sprite;
        [SerializeField] private GameObject _core;

        [Header("Feedbacks")]
        [SerializeField] private MMFeedbacks _onCoreDestructionFeedbacks;

        private SplineFollower _follower;
        private CircleCollider2D _hitbox;
        public int OriginalIndex { get; private set; }
        public bool IsWeak { get; private set; }
        public event Action<EnemyUnit> Killed;
        public event Action<EnemyUnit> Arrived;
        public event Action<EnemyUnit> ReturnedToPool;

        protected override void Awake()
        {
            base.Awake();
            _follower = GetComponent<SplineFollower>();
            _hitbox = GetComponent<CircleCollider2D>();
            Health.OnDeath += OnDeath;
            _follower.onMotionApplied += FaceDirection;
            _follower.onEndReached += OnArrival;
        }

        public void Initialize(SplineComputer road, float distance, float speed, int index, bool weak, int hp)
        {
            OriginalIndex = index;
            IsWeak = weak;
            _view.SetActive(true);
            _core.SetActive(weak);
            Health.Initialize(hp, hp);
            _follower.motion.applyRotation = false;
            _follower.spline = road;
            _follower.RebuildImmediate();
            _follower.SetDistance(distance);
            _follower.followSpeed = speed;
            _follower.follow = true;
        }

        private void FaceDirection() => _sprite.Face(_follower.result.forward);
        private void OnArrival(double percent) => Arrived?.Invoke(this);

        public void Stop()
        {
            _follower.follow = false;
            Health.DamageDisabled();
            _hitbox.enabled = false;
        }

        private void OnDeath()
        {
            Stop();
            _view.SetActive(false);
            Killed?.Invoke(this);
            if (IsWeak)
                _onCoreDestructionFeedbacks?.PlayFeedbacks(transform.position);
        }

        void IPoolSpawnHandler.OnSpawnedFromPool() { }

        void IPoolSpawnHandler.OnDespawnedToPool()
        {
            Stop();
            _follower.spline = null;
            ReturnedToPool?.Invoke(this);
        }

        private void OnDestroy()
        {
            if (_follower == null) return;
            _follower.onMotionApplied -= FaceDirection;
            _follower.onEndReached -= OnArrival;
            Health.OnDeath -= OnDeath;
        }
    }
}
