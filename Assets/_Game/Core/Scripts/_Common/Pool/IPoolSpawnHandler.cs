namespace Game.Pool
{
    public interface IPoolSpawnHandler
    {
        void OnSpawnedFromPool();
        void OnDespawnedToPool();
    }
}
