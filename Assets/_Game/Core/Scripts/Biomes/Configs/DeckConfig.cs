using UnityEngine;
using Game.Core.Enums;

namespace Game.Configs
{
    [CreateAssetMenu(menuName = "Game/Configs/DeckConfig", fileName = "DeckConfig")]
    public class DeckConfig : ScriptableObject
    {
        public DeckType DeckType;
        public GameObject DeckPrefab;
        public Vector3 Offset;
        public Vector3 Scale = Vector3.one;
    }
}
