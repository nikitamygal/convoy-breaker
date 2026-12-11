using System;

namespace Game.Gameplay
{
    public sealed class ReactorHealth
    {
        public event Action<int, int> HealthChanged;
        public event Action Destroyed;

        public int Maximum { get; }
        public int Current { get; private set; }

        public ReactorHealth(int maximum, int startingHealth)
        {
            Maximum = Math.Max(1, maximum);
            Current = Math.Clamp(startingHealth, 0, Maximum);
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || Current == 0)
                return;

            Current = Math.Max(0, Current - amount);
            bool destroyed = Current == 0;
            HealthChanged?.Invoke(Current, Maximum);
            if (destroyed)
                Destroyed?.Invoke();
        }
    }
}
