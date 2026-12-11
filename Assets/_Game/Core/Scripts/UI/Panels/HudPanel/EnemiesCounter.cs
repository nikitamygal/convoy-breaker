using Game.Gameplay;
using TMPro;
using UnityEngine;
using VContainer;

namespace Game.UI
{
    public sealed class EnemiesCounter : UIElement
    {
        [SerializeField] private TMP_Text _value;

        private ConvoyService _convoy;

        [Inject]
        private void Construct(ConvoyService convoy)
        {
            _convoy = convoy;
            _convoy.KillCountChanged += Display;
            Display(_convoy.KilledCount, _convoy.TotalCount);
        }

        private void Display(int killed, int total)
        {
            _value.SetText("{0} / {1}", (float)killed, (float)total);
        }

        private void OnDestroy()
        {
            if (_convoy != null)
                _convoy.KillCountChanged -= Display;
        }
    }
}
