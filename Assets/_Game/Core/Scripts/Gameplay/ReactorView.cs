using DG.Tweening;
using Game.Tools;
using MoreMountains.Feedbacks;
using UnityEngine;
using VContainer;

namespace Game.Gameplay
{
    public sealed class ReactorView : InjectMonoBehaviour
    {
        [SerializeField] private SpriteRenderer _glow;
        [SerializeField] private SpriteRenderer[] _sparks;
        [SerializeField] private MMFeedbacks _damageFeedback;

        private ReactorHealth _health;
        private Sequence _operating;

        [Inject]
        private void Construct(ReactorHealth health)
        {
            _health = health;
            _health.HealthChanged += OnDamage;
            if (isActiveAndEnabled)
                UpdateOperatingState();
        }

        private void OnEnable() => UpdateOperatingState();

        private void UpdateOperatingState()
        {
            if (_health != null && _health.Current > 0)
                StartOperating();
            else
                StopOperating();
        }

        private void StartOperating()
        {
            _glow.enabled = true;
            _operating = DOTween.Sequence().SetLoops(-1);
            _operating.Append(_glow.DOFade(0.55f, 0.9f).SetLoops(2, LoopType.Yoyo));
            for (int i = 0; i < _sparks.Length; i++)
            {
                var spark = _sparks[i];
                spark.enabled = true;
                float start = i * 0.28f;
                _operating.Insert(start, spark.transform.DOLocalMoveY(spark.transform.localPosition.y + 0.4f, 0.8f));
                _operating.Insert(start, spark.DOFade(0.8f, 0.4f).SetLoops(2, LoopType.Yoyo));
            }
        }

        private void OnDamage(int current, int maximum)
        {
            if (!isActiveAndEnabled)
                return;

            _damageFeedback.PlayFeedbacks();
            if (current == 0)
                StopOperating();
        }

        private void StopOperating()
        {
            _operating?.Rewind();
            _operating?.Kill();
            _operating = null;
            _glow.enabled = false;
            foreach (var spark in _sparks)
                spark.enabled = false;
        }

        private void OnDisable() => StopOperating();

        private void OnDestroy()
        {
            if (_health != null)
                _health.HealthChanged -= OnDamage;
        }
    }
}
