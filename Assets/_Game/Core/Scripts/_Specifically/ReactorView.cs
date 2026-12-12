using DG.Tweening;
using Game.Tools;
using UnityEngine;
using VContainer;

namespace Game.Gameplay
{
    public sealed class ReactorView : InjectMonoBehaviour
    {
        [SerializeField] private SpriteRenderer _housing;
        [SerializeField] private Sprite _activeSprite;
        [SerializeField] private Sprite _destroyedSprite;
        [SerializeField] private SpriteRenderer _glow;
        [SerializeField] private SpriteRenderer[] _sparks;

        private Health _health;
        private Sequence _operating;

        [Inject]
        private void Construct(Reactor reactor)
        {
            _health = reactor.Health;
            _health.HealthChanged += OnHealthChanged;
            if (isActiveAndEnabled)
                UpdateOperatingState();
        }

        private void OnEnable() => UpdateOperatingState();

        private void OnHealthChanged(int current, int maximum)
        {
            if (isActiveAndEnabled)
                UpdateOperatingState();
        }

        private void UpdateOperatingState()
        {
            bool destroyed = _health != null && _health.Current == 0;
            _housing.sprite = destroyed ? _destroyedSprite : _activeSprite;
            if (_health != null && !destroyed)
                StartOperating();
            else
                StopOperating();
        }

        private void StartOperating()
        {
            if (_operating != null)
                return;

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
                _health.HealthChanged -= OnHealthChanged;
        }
    }
}
