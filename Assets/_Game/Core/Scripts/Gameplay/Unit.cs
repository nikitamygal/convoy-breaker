using UnityEngine;

namespace Game.Gameplay
{
    [RequireComponent(typeof(Health), typeof(DamageDealer))]
    public abstract class Unit : MonoBehaviour
    {
        public Health Health { get; private set; }
        public DamageDealer DamageDealer { get; private set; }

        protected virtual void Awake()
        {
            Health = GetComponent<Health>();
            DamageDealer = GetComponent<DamageDealer>();
        }
    }
}
