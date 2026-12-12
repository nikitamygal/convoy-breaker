using UnityEngine;

namespace Game.UI.PopupWindow
{
    public interface IPopupContent
    {
        /// <summary>
        /// Optional popup title override
        /// </summary>
        string PopupTitle { get; }

        // Null uses the shared popup defaults. Sizes and padding are in Canvas units.
        Vector2? FixedSize => null;
        float? PaddingTop => null;
        float? PaddingBottom => null;
    }
}
