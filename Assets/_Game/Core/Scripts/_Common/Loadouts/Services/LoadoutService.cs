using Game.Configs;
using Game.Core.Enums;

namespace Game.Core.Loadouts
{
    public class LoadoutService : ILoadoutService
    {
        private readonly GameplayConfig _gameplayConfig;

        public LoadoutService(GameplayConfig gameplayConfig)
        {
            _gameplayConfig = gameplayConfig;
        }

        public ItemSettingsConfig GetSelectedItem(ItemType itemType)
        {
            if (_gameplayConfig?.DefaultLoadout != null
                && _gameplayConfig.DefaultLoadout.TryGetValue(itemType, out ItemSettingsConfig defaultItem))
            {
                return defaultItem;
            }

            return null;
        }
    }
}
