using UnityEngine;

namespace CelestialFarm
{
    // Last stage of the sound, next to the listener. Loud moments are rounded off, a hard cut would crackle.
    public sealed class Limiter : MonoBehaviour
    {
        public const float Untouched = .7f;

        void OnAudioFilterRead(float[] data, int channels)
        {
            for (int i = 0; i < data.Length; i++) data[i] = Soften(data[i]);
        }

        // Keeps everything up to Untouched and bends the rest towards 1 without reaching it.
        public static float Soften(float wave)
        {
            const float room = 1 - Untouched;
            float over = Mathf.Abs(wave) - Untouched;
            if (over <= 0) return wave;
            float size = 1 - room * room / (over + room);
            return wave < 0 ? -size : size;
        }
    }
}
