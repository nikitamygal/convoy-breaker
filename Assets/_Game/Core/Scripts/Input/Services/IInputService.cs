using System;
using UnityEngine;

namespace Game.Core.Input
{
    public interface IInputService
    {
        event Action TouchDown;
        // Raised once when an accepted pointer is released or canceled.
        event Action TouchEnded;

        Vector2 PointerPosition { get; }
        bool IsPressed { get; }

        void CancelInput();
    }
}
