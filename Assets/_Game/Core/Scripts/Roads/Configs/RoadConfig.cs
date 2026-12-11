using Dreamteck.Splines;
using UnityEngine;

namespace Game.Configs
{
    [CreateAssetMenu(menuName = "Game/Configs/RoadConfig", fileName = "RoadConfig")]
    public class RoadConfig : ScriptableObject
    {
        [SerializeField] private SplineComputer _roadPrefab;
        public SplineComputer RoadPrefab => _roadPrefab;
    }
}
