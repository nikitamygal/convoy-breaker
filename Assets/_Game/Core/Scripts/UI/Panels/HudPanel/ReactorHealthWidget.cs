using DG.Tweening;
using Game.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Game.UI
{
    public sealed class ReactorHealthWidget : UIElement
    {
        [SerializeField] private Image _fill;
        [SerializeField] private TMP_Text _value;

        private ReactorHealth _health;
        private Tween _tween;

        [Inject]
        private void Construct(ReactorHealth health)
        {
            _health = health;
            _health.HealthChanged += OnHealthChanged;
            Synchronize();
        }

        private void OnEnable() => Synchronize();

        private void Synchronize()
        {
            if (_health == null)
                return;

            _fill.fillAmount = (float)_health.Current / _health.Maximum;
            _value.text = $"{_health.Current} / {_health.Maximum}";
        }

        private void OnHealthChanged(int current, int maximum)
        {
            if (!isActiveAndEnabled)
                return;

            _value.text = $"{current} / {maximum}";
            _tween?.Kill();
            _tween = _fill.DOFillAmount((float)current / maximum, 0.22f).SetEase(Ease.OutQuad);
        }

        private void OnDisable() => _tween?.Kill();

        private void OnDestroy()
        {
            if (_health != null)
                _health.HealthChanged -= OnHealthChanged;
        }
    }
}
