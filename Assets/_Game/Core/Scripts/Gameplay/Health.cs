using System;
using UnityEngine;

namespace Game.Gameplay
{
    public class Health : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _maximum = 12;
        private int? _current;

        public int Maximum => _maximum;
        public int Current => _current ?? Maximum;
        public event Action<int, int> HealthChanged;
        public event Action<int> Damaged;
        public event Action Destroyed;

        public void Initialize(int maximum, int startingHealth)
        {
            _maximum = Mathf.Max(1, maximum);
            _current = Mathf.Clamp(startingHealth, 0, Maximum);
            HealthChanged?.Invoke(Current, Maximum);
        }

        public void TakeDamage(int amount)
        {
            if (!isActiveAndEnabled || Current == 0 || amount <= 0)
                return;

            int damage = Mathf.Min(Current, amount);
            int remaining = Current - damage;
            _current = remaining;
            HealthChanged?.Invoke(remaining, Maximum);
            Damaged?.Invoke(damage);
            if (remaining == 0)
                Destroyed?.Invoke();
        }
    }
}
