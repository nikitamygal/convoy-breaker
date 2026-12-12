using DG.Tweening;
using Game.Configs;
using Game.Events;
using Game.Events.Gameplay;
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

        private IEventBus _eventBus;
        private Tween _tween;

        [Inject]
        private void Construct(IEventBus eventBus, GameplayConfig config)
        {
            _eventBus = eventBus;
            _eventBus.Subscribe<ReactorHealthChanged>(OnHealthChanged);
            Display(config.ReactorStartingHealth, config.ReactorMaxHealth, false);
        }

        private void OnHealthChanged(ReactorHealthChanged change)
        {
            Display(change.Current, change.Maximum, isActiveAndEnabled);
        }

        private void Display(float current, float maximum, bool animate)
        {
            _value.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(maximum)}";
            float fraction = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
            _tween?.Kill();
            if (animate)
                _tween = _fill.DOFillAmount(fraction, 0.22f).SetEase(Ease.OutQuad);
            else
                _fill.fillAmount = fraction;
        }

        private void OnDisable() => _tween?.Complete();

        private void OnDestroy()
        {
            _eventBus?.Unsubscribe<ReactorHealthChanged>(OnHealthChanged);
        }
    }
}
