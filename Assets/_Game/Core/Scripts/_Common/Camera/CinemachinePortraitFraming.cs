using Unity.Cinemachine;
using UnityEngine;

namespace Game.CameraTools
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CinemachineCamera))]
    public sealed class CinemachinePortraitFraming : CinemachineExtension
    {
        private const float ReferenceAspect = 9f / 16f;

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize)
                return;

            var lens = state.Lens;
            if (!lens.Orthographic || lens.Aspect <= 0f)
                return;

            // Fit the authored width on taller displays while retaining Feel's lens changes.
            lens.OrthographicSize *= Mathf.Max(1f, ReferenceAspect / lens.Aspect);
            state.Lens = lens;
        }
    }
}
