using UnityEngine;

namespace Game.Core.Input
{
    public interface IInputService
    {
        Vector2 PointerPosition { get; }
        bool IsPressed { get; }

        void CancelInput();
    }
}
