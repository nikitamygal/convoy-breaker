using System;
using Dreamteck.Splines;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace Game.Gameplay
{
    [RequireComponent(typeof(SplineFollower), typeof(CircleCollider2D))]
    public sealed class EnemyUnit : Unit
    {
        [Header("Bindings")]
        [SerializeField] private GameObject _view;
        [SerializeField] private DirectionalSprite _sprite;
        [SerializeField] private Transform _barFill;
        [SerializeField] private GameObject _core;

        [Header("Feedbacks")]
        [SerializeField] private MMFeedbacks _onDamageFeedbacks;
        [SerializeField] private MMFeedbacks _onDestructionFeedbacks;
        [SerializeField] private MMFeedbacks _onCoreDestructionFeedbacks;

        private SplineFollower _follower;
        public int OriginalIndex { get; private set; }
        public bool IsWeak { get; private set; }
        public event Action<EnemyUnit> Killed;
        public event Action<EnemyUnit> Arrived;

        public void Initialize(SplineComputer road, float distance, float speed, int index, bool weak, int hp)
        {
            OriginalIndex = index;
            IsWeak = weak;
            _core.SetActive(weak);
            Health.Initialize(hp, hp);
            Health.HealthChanged += UpdateBar;
            Health.Damaged += OnDamaged;
            Health.Destroyed += OnDeath;
            _follower = GetComponent<SplineFollower>();
            _follower.motion.applyRotation = false;
            _follower.spline = road;
            _follower.RebuildImmediate();
            _follower.onMotionApplied += FaceDirection;
            _follower.onEndReached += OnArrival;
            _follower.SetDistance(distance);
            _follower.followSpeed = speed;
            _follower.follow = true;
        }

        private void FaceDirection() => _sprite.Face(_follower.result.forward);
        private void OnArrival(double percent) => Arrived?.Invoke(this);

        private void UpdateBar(int current, int maximum)
        {
            _barFill.localScale = new Vector3((float)current / maximum, 1f, 1f);
        }

        private void OnDamaged(int amount)
        {
            if (Health.Current > 0)
                _onDamageFeedbacks.PlayFeedbacks();
        }

        public void Stop()
        {
            _follower.follow = false;
            Health.enabled = false;
            GetComponent<CircleCollider2D>().enabled = false;
        }

        private void OnDeath()
        {
            Stop();
            _view.SetActive(false);
            Killed?.Invoke(this);
            (IsWeak ? _onCoreDestructionFeedbacks : _onDestructionFeedbacks).PlayFeedbacks(transform.position);
        }

        private void OnDestroy()
        {
            if (_follower == null) return;
            _follower.onMotionApplied -= FaceDirection;
            _follower.onEndReached -= OnArrival;
            Health.HealthChanged -= UpdateBar;
            Health.Damaged -= OnDamaged;
            Health.Destroyed -= OnDeath;
        }
    }
}
