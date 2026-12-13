using System;
using Game.Configs;
using Game.Core.Input;
using Game.Tools;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Gameplay
{
    public sealed class Turret : InjectMonoBehaviour, IInitializable, IDisposable
    {
        [SerializeField] private TurretOrientation _orientation;
        [SerializeField] private TurretShooting _shooting;
        [Inject] private readonly IInputService _input;
        [Inject] private readonly IGameplayService _gameplay;
        [Inject] private readonly GameplayConfig _config;
        [Inject] private readonly Camera _camera;
        private bool _subscribed;

        public void Initialize()
        {
            if (_subscribed) return;
            _subscribed = true;
            _gameplay.GameState.OnStateChange += OnStateChange;
        }

        private void Update()
        {
            if (!_subscribed || _gameplay.GameState.CurrentState != GameStates.Play) return;
            if (_input.IsPressed)
                _orientation.Aim(_camera, _input.PointerPosition, _config.AimDeadZone, _config.AimSharpness, Time.deltaTime);
            _shooting.TickShooting(_input.IsPressed, _config, _gameplay, Time.deltaTime);
        }

        private void OnStateChange()
        {
            var state = _gameplay.GameState;
            if (state.CurrentState == GameStates.Play)
            {
                if (state.PreviousState == GameStates.Start)
                    _orientation.ResetOrientation();
                return;
            }

            _input.CancelInput();
            _shooting.ResetShooting();
        }

        private void OnDisable()
        {
            if (!_subscribed) return;
            _input.CancelInput();
            _shooting.ResetShooting();
        }

        public void Dispose()
        {
            if (!_subscribed) return;
            _subscribed = false;
            _gameplay.GameState.OnStateChange -= OnStateChange;
        }
    }
}
