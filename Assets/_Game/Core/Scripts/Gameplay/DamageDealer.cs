using UnityEngine;

namespace Game.Gameplay
{
    public sealed class DamageDealer : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _damage = 100;
        public void DealDamage(Health target) => target.TakeDamage(_damage);
    }
}
