using UnityEngine;

namespace Game.Configs
{
    [CreateAssetMenu(menuName = "Game/Configs/DeckListConfig", fileName = "DeckListConfig")]
    public class DeckListConfig : ScriptableObject
    {
        public DeckConfig[] List;

        public DeckConfig GetDeck(int level)
        {
            if (List == null || List.Length == 0)
            {
                Debug.LogError("Deck list is empty. Please assign decks in DeckListConfig.");
                return null;
            }

            int deckIndex = level % List.Length;
            return List[deckIndex];
        }
    }
}
