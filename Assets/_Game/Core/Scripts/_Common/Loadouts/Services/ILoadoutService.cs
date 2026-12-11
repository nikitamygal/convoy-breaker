using Game.Configs;
using Game.Core.Enums;

namespace Game.Core.Loadouts
{
    public interface ILoadoutService
    {
        ItemSettingsConfig GetSelectedItem(ItemType itemType);
    }
}
