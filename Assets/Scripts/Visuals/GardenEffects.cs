using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    public sealed class GardenEffects : MonoBehaviour
    {
        struct Particle
        {
            public SpriteRenderer sprite;
            public Vector2 point, velocity;
            public float remaining, life, size;
            public bool drop;
        }

        const int Capacity = 320;
        readonly Particle[] particles = new Particle[Capacity];
        int next;
        RectTransform overlay;
        GardenController owner;

        public void Init(RectTransform parent)
        {
            overlay = parent;
            owner = GetComponent<GardenController>();
        }

        public void Burst(Vector2 at, Color tint, int count, float distance)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 direction = Random.insideUnitCircle.normalized;
                Spawn(at, direction * Random.Range(.5f, 2.7f) * distance + Vector2.up * .85f,
                    tint, Random.Range(.39f, .86f), false);
            }
        }

        public void Drops(Vector2 at, int count)
        {
            for (int i = 0; i < count; i++)
                Spawn(at + new Vector2(Random.Range(-.62f, .66f), Random.Range(.84f, 1.9f)),
                    new Vector2(-.37f, -3.18f), Art.ColorOf("96EDFF"), Random.Range(.33f, .64f), true);
        }

        void Spawn(Vector2 at, Vector2 speed, Color tint, float lifetime, bool water)
        {
            ref Particle dot = ref particles[next++ % Capacity];
            if (!dot.sprite)
                dot.sprite = Art.Place(transform, "Particle", Art.Sparkle, at, Vector2.one, 2000);
            dot.sprite.enabled = true;
            dot.sprite.sprite = water ? Art.Petal : Art.Sparkle;
            dot.sprite.color = tint;
            dot.sprite.transform.localPosition = at;
            dot.sprite.transform.localScale = Vector3.zero;
            dot.sprite.transform.rotation = Quaternion.Euler(0, 0, water ? 82 : Random.Range(-45f, 45f));
            dot.point = at;
            dot.velocity = speed;
            dot.life = dot.remaining = lifetime;
            dot.drop = water;
            dot.size = Random.Range(.09f, .23f);
        }

        void Update()
        {
            if (owner.Paused) return;
            for (int i = 0; i < particles.Length; i++)
            {
                ref Particle dot = ref particles[i];
                if (dot.remaining <= 0) continue;
                dot.remaining -= Time.deltaTime;
                if (dot.remaining <= 0) { dot.sprite.enabled = false; continue; }
                float t = dot.remaining / dot.life;
                dot.point += dot.velocity * Time.deltaTime;
                dot.velocity.y -= Time.deltaTime * 2.8f;
                dot.sprite.transform.localPosition = dot.point;
                dot.sprite.transform.localScale = Vector3.one * (dot.size * Mathf.Sin(t * Mathf.PI));
                dot.sprite.color = Ui.Alpha(dot.sprite.color, Mathf.Min(1, t * 3));
            }
        }

        public void Caption(Vector2 origin, string message, Color color) => StartCoroutine(Float(origin, message, color));
        // Numbers over a monster are bigger and shorter than sentences over a plant.
        public void Number(Vector2 origin, string message, Color color, bool strong) =>
            StartCoroutine(Float(origin + Random.insideUnitCircle * .28f, message, color, strong ? 34 : 25, .7f));

        IEnumerator Float(Vector2 origin, string message, Color color, int size = 21, float seconds = 1.13f)
        {
            var pos = WorldLabels.ToLayer(origin);
            Text text = Ui.Center(overlay, message, pos.x - 188, pos.y - 100, 376, 45, size, color, true);
            var edge = text.gameObject.AddComponent<Outline>();
            edge.effectColor = Ui.Deep;
            edge.effectDistance = new Vector2(2, -2);
            for (float t = 0; t < 1; t += Time.deltaTime / seconds)
            {
                text.rectTransform.anchoredPosition = new Vector2(pos.x - 188, 100 - pos.y + 45 * t);
                text.color = Ui.Alpha(color, Mathf.Clamp01(3 - t * 3));
                yield return null;
            }
            Destroy(text.gameObject);
        }

        public void Wave(Vector2 origin, Color color, float radius) => StartCoroutine(Ripple(origin, color, radius));
        IEnumerator Ripple(Vector2 origin, Color color, float radius)
        {
            var r = Art.Place(transform, "Spell", Art.Ring, origin, Vector2.one, 1900, color);
            for (float t = 0; t < 1; t += Time.deltaTime / .57f)
            {
                Art.Size(r, Vector2.one * Mathf.Lerp(.3f, radius * 2.1f, 1 - (1 - t) * (1 - t)));
                r.color = Ui.Alpha(color, 1 - t * t);
                yield return null;
            }
            Destroy(r.gameObject);
        }
    }
}
