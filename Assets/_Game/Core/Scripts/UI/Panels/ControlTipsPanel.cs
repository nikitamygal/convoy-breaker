using System;
using DG.Tweening;
using Game.Core.Input;
using Game.Gameplay;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

namespace Game.UI
{
    public sealed class ControlTipsPanel : UIPanel, IInitializable, IDisposable
    {
        [SerializeField] private RectTransform _layout;
        [SerializeField] private RectTransform _textHint;
        [SerializeField] private RectTransform _hand;
        [SerializeField] private Image _touchRings;
        [SerializeField] private Transform _turretPivot;
        [SerializeField, Min(0.01f)] private float _sweepDuration = 1.4f;
        [SerializeField, Min(0.01f)] private float _ringDuration = 0.85f;
        [SerializeField, Min(1f)] private float _trajectoryRadius = 180f;

        private RectTransform _panel;
        private IInputService _input;
        private IGameplayService _gameplay;
        private Camera _gameplayCamera;
        private Tween _sweep;
        private Tween _pulse;
        private GameStates _observedState;
        private float _sweepProgress;
        private bool _initialized;
        private bool _usedControls;
        private bool _paused;

        [Inject]
        private void Construct(IInputService input, IGameplayService gameplay, Camera gameplayCamera)
        {
            _input = input;
            _gameplay = gameplay;
            _gameplayCamera = gameplayCamera;
        }

        private void Awake()
        {
            _textHint.gameObject.SetActive(false);
            _hand.gameObject.SetActive(false);
        }

        void IInitializable.Initialize()
        {
            if (_initialized) return;

            _panel = (RectTransform)transform;
            ResizeLayout();
            _sweep = DOTween.To(() => _sweepProgress, value => _sweepProgress = value, 1f, _sweepDuration)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).Pause();
            _pulse = DOTween.To(() => 0f, AnimateRings, 1f, _ringDuration)
                .SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart).Pause();
            AnimateRings(0f);

            _initialized = true;
            _gameplay.GameState.OnStateChange += OnStateChanged;
            _input.TouchDown += OnTouchDown;
            _input.TouchEnded += RefreshVisibility;
            OnStateChanged();
        }

        private void OnEnable()
        {
            if (_initialized) RefreshVisibility();
        }

        private void OnDisable()
        {
            if (_initialized) SetHandVisible(false);
        }

        private void OnRectTransformDimensionsChange()
        {
            if (_initialized) ResizeLayout();
        }

        private void LateUpdate()
        {
            if (!_initialized) return;

            // The settings popup pauses via the existing time manager.
            if (_paused != (Time.timeScale <= 0f)) RefreshVisibility();
            if (_hand.gameObject.activeSelf) PositionHand();
        }

        private void OnStateChanged()
        {
            var state = _gameplay.GameState;
            // Gameplay can enter Play synchronously while notifying listeners about Start.
            if (_observedState != state.CurrentState && state.CurrentState == GameStates.Play &&
                state.PreviousState == GameStates.Start)
            {
                _usedControls = false;
                _sweep.Rewind();
                _pulse.Rewind();
            }

            _observedState = state.CurrentState;
            RefreshVisibility();
        }

        private void OnTouchDown()
        {
            if (_gameplay.GameState.CurrentState == GameStates.Play && Time.timeScale > 0f)
                _usedControls = true;

            RefreshVisibility();
        }

        private void RefreshVisibility()
        {
            _paused = Time.timeScale <= 0f;
            bool playing = isActiveAndEnabled && !_paused && _gameplay.GameState.CurrentState == GameStates.Play;
            _textHint.gameObject.SetActive(playing && !_usedControls);
            SetHandVisible(playing && !_input.IsPressed);
        }

        private void SetHandVisible(bool visible)
        {
            if (_hand.gameObject.activeSelf == visible) return;

            if (visible)
            {
                PositionHand();
                _hand.gameObject.SetActive(true);
                _sweep.Play();
                _pulse.Play();
            }
            else
            {
                _hand.gameObject.SetActive(false);
                _sweep.Pause();
                _pulse.Pause();
            }
        }

        private void ResizeLayout()
        {
            // The panel uses the reference artwork's width as layout units.
            _layout.localScale = Vector3.one * (_panel.rect.width / _layout.rect.width);
        }

        private void PositionHand()
        {
            Vector2 screenPivot = _gameplayCamera.WorldToScreenPoint(_turretPivot.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_layout, screenPivot, null, out Vector2 pivot);

            // Fit the full semicircle around the pivot above the hint and inside the canvas.
            float left = pivot.x - _layout.rect.xMin + _hand.rect.xMin;
            float right = _layout.rect.xMax - pivot.x - _hand.rect.xMax;
            float below = pivot.y + _hand.rect.yMin - (_textHint.anchoredPosition.y + _textHint.rect.yMax);
            float radius = Mathf.Max(0f, Mathf.Min(_trajectoryRadius, Mathf.Min(below, Mathf.Min(left, right))));

            float angle = Mathf.PI * _sweepProgress;
            _hand.anchoredPosition = pivot + radius * new Vector2(-Mathf.Cos(angle), -Mathf.Sin(angle));
        }

        private void AnimateRings(float progress)
        {
            _touchRings.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1.25f, progress);
            Color color = _touchRings.color;
            color.a = Mathf.Lerp(0.9f, 0f, progress);
            _touchRings.color = color;
        }

        void IDisposable.Dispose()
        {
            if (!_initialized) return;

            _gameplay.GameState.OnStateChange -= OnStateChanged;
            _input.TouchDown -= OnTouchDown;
            _input.TouchEnded -= RefreshVisibility;
            _sweep.Kill();
            _pulse.Kill();
            _initialized = false;
        }
    }
}
