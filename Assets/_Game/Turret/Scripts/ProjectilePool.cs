using MoreMountains.Tools;

namespace Game.Gameplay
{
    // Reuse Feel's pool storage and expansion with ownership confined to this turret.
    public sealed class ProjectilePool : MMSimpleObjectPooler
    {
        protected override void Awake()
        {
            MutualizeWaitingPools = false;
            NestWaitingPool = true;
            NestUnderThis = true;
            FillObjectPool();
        }

        // Awake fills the pool in its owning scene. No global pool singleton or scene-load
        // subscription is needed; destroying the turret also destroys its nested projectiles.
        protected override void OnEnable() { }
    }
}
