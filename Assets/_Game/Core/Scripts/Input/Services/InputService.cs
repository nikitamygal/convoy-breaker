using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using VContainer.Unity;

namespace Game.Core.Input
{
    // Own one physical pointer until release; additional fingers never take over a hold.
    public class InputService : IInputService, IInitializable, ITickable, IDisposable
    {
        public event Action TouchDown;
        public event Action TouchEnded;

        public Vector2 PointerPosition { get; private set; }
        public bool IsPressed { get; private set; }

        private readonly List<RaycastResult> _uiHits = new();
        private TouchControl _touch;
        private Mouse _mouse;
        private int _touchId;
        private bool _initialized;
        private bool _requiresRelease;
        private bool _disposed;
        private PointerEventData _pointerEvent;
        private EventSystem _eventSystem;

        public void Initialize()
        {
            if (_initialized || _disposed) return;
            _initialized = true;
            Application.focusChanged += OnFocusChanged;
            InputSystem.onDeviceChange += OnDeviceChanged;
        }

        public void Tick()
        {
            if (_disposed) return;
            if (!Application.isFocused)
            {
                CancelInput();
                return;
            }
            if (_requiresRelease)
            {
                if (!AnyPointerHeld()) _requiresRelease = false;
                return;
            }
            if (_touch != null)
            {
                if (_touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled)
                {
                    CancelInput();
                    return;
                }
                if (!_touch.press.isPressed || _touch.touchId.ReadValue() != _touchId)
                {
                    Release();
                    return;
                }
                PointerPosition = _touch.position.ReadValue();
                return;
            }
            if (_mouse != null)
            {
                PointerPosition = _mouse.position.ReadValue();
                if (!_mouse.leftButton.isPressed) Release();
                return;
            }
            var screen = Touchscreen.current;
            if (screen != null)
            {
                foreach (var touch in screen.touches)
                {
                    if (!touch.press.wasPressedThisFrame || !touch.press.isPressed) continue;
                    _touch = touch;
                    _touchId = touch.touchId.ReadValue();
                    Begin(touch.position.ReadValue());
                    return;
                }
                // Do not turn another held finger into a fresh mouse gesture.
                foreach (var touch in screen.touches)
                    if (touch.press.isPressed) return;
            }
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && mouse.leftButton.isPressed)
            {
                _mouse = mouse;
                Begin(mouse.position.ReadValue());
            }
        }

        private void Begin(Vector2 position)
        {
            PointerPosition = position;
            if (IsOverInteractiveUI(position))
            {
                CancelInput();
                return;
            }
            IsPressed = true;
            TouchDown?.Invoke();
        }

        private bool IsOverInteractiveUI(Vector2 position)
        {
            var system = EventSystem.current;
            if (system == null) return false;
            if (_eventSystem != system)
            {
                _eventSystem = system;
                _pointerEvent = new PointerEventData(system);
            }
            _pointerEvent.Reset();
            _pointerEvent.position = position;
            _uiHits.Clear();
            system.RaycastAll(_pointerEvent, _uiHits);
            foreach (var hit in _uiHits)
            {
                var target = hit.gameObject;
                if (ExecuteEvents.GetEventHandler<IPointerDownHandler>(target) != null ||
                    ExecuteEvents.GetEventHandler<IPointerClickHandler>(target) != null ||
                    ExecuteEvents.GetEventHandler<IDragHandler>(target) != null ||
                    ExecuteEvents.GetEventHandler<IScrollHandler>(target) != null)
                    return true;
            }
            return false;
        }

        private static bool AnyPointerHeld()
        {
            if (Mouse.current != null && Mouse.current.leftButton.isPressed) return true;
            if (Touchscreen.current != null)
                foreach (var touch in Touchscreen.current.touches)
                    if (touch.press.isPressed) return true;
            return false;
        }

        private void Release() => End(AnyPointerHeld());

        public void CancelInput() => End(true);

        private void End(bool requiresRelease)
        {
            bool wasPressed = IsPressed;
            _requiresRelease = requiresRelease;
            _touch = null;
            _mouse = null;
            IsPressed = false;
            if (wasPressed) TouchEnded?.Invoke();
        }

        private void OnFocusChanged(bool focused)
        {
            if (!focused) CancelInput();
        }

        private void OnDeviceChanged(InputDevice device, InputDeviceChange change)
        {
            if ((_touch?.device == device || _mouse == device) &&
                (change == InputDeviceChange.Disconnected || change == InputDeviceChange.Removed ||
                 change == InputDeviceChange.Disabled)) CancelInput();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            CancelInput();
            if (!_initialized) return;
            Application.focusChanged -= OnFocusChanged;
            InputSystem.onDeviceChange -= OnDeviceChanged;
        }
    }
}
