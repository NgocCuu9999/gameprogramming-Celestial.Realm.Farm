using UnityEngine;

namespace CelestialFarm
{
    // Marks a lantern or a fire in the scene. SkyEffects lights it after dusk.
    public sealed class LightSpot : MonoBehaviour
    {
        public Color color = new Color(1, .72f, .38f);
        public float radius = 1.6f;
        public bool always;
    }
}
