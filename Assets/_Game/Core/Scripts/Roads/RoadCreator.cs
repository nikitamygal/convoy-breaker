using Dreamteck.Splines;
using Game.Configs;
using UnityEngine;

namespace Game.Roads
{
    public class RoadCreator : MonoBehaviour
    {
        public SplineComputer ActiveSpline { get; private set; }

        public void CreateRoad(RoadConfig config)
        {
            if (ActiveSpline != null)
            {
                ActiveSpline.gameObject.SetActive(false);
                Destroy(ActiveSpline.gameObject);
                ActiveSpline = null;
            }

            if (config == null) return;
            if (config.RoadPrefab == null)
            {
                Debug.LogError($"Road prefab is missing from {config.name}.", config);
                return;
            }

            ActiveSpline = Instantiate(config.RoadPrefab, transform, false);
            ActiveSpline.transform.localPosition += config.Offset;
        }
    }
}
