using UnityEngine;
using Game.Configs;
using Game.Tools;
using VContainer;

namespace Game.Decks
{
    public class DeckCreator : InjectMonoBehaviour
    {
        [Inject] private readonly IObjectResolver _resolver;

        public void CreateDeck(DeckConfig deckConfig)
        {
            if (deckConfig == null)
            {
                Debug.LogError("DeckConfig is not assigned.");
                return;
            }
            if (deckConfig.DeckPrefab == null)
            {
                Debug.LogError($"Deck prefab of type {deckConfig.DeckType} is not assigned.");
                return;
            }

            ClearDeck();
            GameObject deck = Instantiate(deckConfig.DeckPrefab, transform.position + deckConfig.Offset, Quaternion.identity, transform);
            _resolver?.InjectAndInitialize(deck);
            deck.transform.localScale = deckConfig.Scale;
        }

        private void ClearDeck()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (child == null)
                    continue;

                child.gameObject.SetActive(false);

                if (Application.isPlaying)
                    Destroy(child.gameObject);
                else
                    DestroyImmediate(child.gameObject);
            }
        }
    }
}
