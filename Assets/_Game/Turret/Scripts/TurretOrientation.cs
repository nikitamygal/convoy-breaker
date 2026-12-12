using UnityEngine;

namespace Game.Gameplay
{
    public sealed class TurretOrientation : MonoBehaviour
    {
        [SerializeField] private Transform _gunPivot;
        private Quaternion _initialRotation;

        public Transform GunPivot => _gunPivot;

        private void Awake() => _initialRotation = _gunPivot.localRotation;

        public bool Aim(Camera camera, Vector2 screenPosition, float deadZone, float sharpness, float deltaTime)
        {
            var plane = new Plane(Vector3.forward, _gunPivot.position);
            var ray = camera.ScreenPointToRay(screenPosition);
            if (!plane.Raycast(ray, out float distance)) return false;
            // Absolute inverted aiming around the mount, independent of drag history.
            Vector2 direction = _gunPivot.position - ray.GetPoint(distance);
            if (direction.sqrMagnitude <= deadZone * deadZone) return false;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            _gunPivot.rotation = Quaternion.Slerp(_gunPivot.rotation, Quaternion.Euler(0f, 0f, angle),
                1f - Mathf.Exp(-sharpness * deltaTime));
            return true;
        }

        public void ResetOrientation() => _gunPivot.localRotation = _initialRotation;
    }
}
