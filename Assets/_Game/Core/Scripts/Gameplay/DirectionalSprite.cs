using UnityEngine;

namespace Game.Gameplay
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DirectionalSprite : MonoBehaviour
    {
        [Tooltip("Eight sprites counterclockwise, starting at east.")]
        [SerializeField] private Sprite[] _directions;
        [SerializeField, Range(0f, 15f)] private float _hysteresis = 4f;
        private SpriteRenderer _renderer;
        private int _sector = -1;

        private void Awake() => _renderer = GetComponent<SpriteRenderer>();

        public void Face(Vector2 tangent)
        {
            if (tangent.sqrMagnitude < 0.000001f)
                return;

            float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
            if (_sector >= 0 && Mathf.Abs(Mathf.DeltaAngle(_sector * 45f, angle)) <= 22.5f + _hysteresis)
                return;

            _sector = (Mathf.RoundToInt(angle / 45f) + 8) % 8;
            _renderer.sprite = _directions[_sector];
        }
    }
}
