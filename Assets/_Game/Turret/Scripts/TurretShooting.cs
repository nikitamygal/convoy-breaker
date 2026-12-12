using Game.Configs;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace Game.Gameplay
{
    public sealed class TurretShooting : MonoBehaviour
    {
        [SerializeField] private Transform _muzzle;
        [SerializeField] private ProjectilePool _projectilePool;
        [SerializeField] private MMFeedbacks _onShootingFeedback;
        private float _cooldown;
        private bool _isShooting;

        public Transform Muzzle => _muzzle;

        public void TickShooting(bool held, GameplayConfig config, IGameplayService gameplay, float deltaTime)
        {
            _cooldown -= deltaTime;
            if (!held || gameplay.GameState.CurrentState != GameStates.Play)
            {
                StopShooting();
                _cooldown = Mathf.Max(0f, _cooldown);
                return;
            }
            if (_cooldown > 0f) return;
            var instance = _projectilePool.GetPooledGameObject();
            if (instance == null) return;
            instance.GetComponent<Projectile>().Launch(_muzzle.position, _muzzle.rotation, config, gameplay);
            _cooldown += 1f / Mathf.Max(0.01f, config.FireRate);
            _isShooting = true;
            _onShootingFeedback?.PlayFeedbacks(_muzzle.position);
        }

        private void StopShooting()
        {
            if (!_isShooting) return;
            _isShooting = false;
            _onShootingFeedback?.StopFeedbacks();
        }

        public void ResetShooting()
        {
            _cooldown = 0f;
            StopShooting();
            foreach (var projectile in _projectilePool.GetComponentsInChildren<Projectile>(true))
                projectile.ReturnToPool(true);
        }
    }
}
