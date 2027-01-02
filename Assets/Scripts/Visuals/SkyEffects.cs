using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    // Season colours, day and night, lanterns, rain, snow, leaves, mist and lightning. The altar above the clouds has a sky of its own.
    public sealed class SkyEffects : MonoBehaviour
    {
        struct Fall
        {
            public SpriteRenderer sprite;
            public Vector2 at;
            public float depth, turn;
        }

        static readonly int SeasonId = Shader.PropertyToID("_CelestialSeason");
        static readonly Color Dark = Art.ColorOf("5567A8"), Dusk = Art.ColorOf("FFC79B");
        readonly Fall[] falls = new Fall[150];
        readonly List<SpriteRenderer> lights = new List<SpriteRenderer>();
        readonly List<LightSpot> spots = new List<LightSpot>();
        const int Trunk = 10, Arm = 3;
        readonly SpriteRenderer[] fog = new SpriteRenderer[7], flies = new SpriteRenderer[26], bolt = new SpriteRenderer[Trunk + 2 * Arm];
        SpriteRenderer night, flash, halo, lantern;
        Transform walker;
        Landscape view;
        Farm farm;
        Transform holder;
        Weather shown;
        float amount, time, flashLeft, nextBolt = 4, wetness;
        Color tint = Color.white;
        public System.Func<Vector2> OnBolt;

        public void Init(Farm rules, Landscape landscape, Transform player)
        {
            farm = rules;
            view = landscape;
            walker = player;
            holder = new GameObject("Sky").transform;
            night = Cover("Night", "Tint", 3000, Color.white);
            flash = Cover("Flash", "Glow", 3400, Color.clear);
            halo = Art.Place(holder, "Lightning halo", Art.Glow, Vector2.zero, Vector2.one, 3299, Color.clear);
            halo.sharedMaterial = Art.Paint("Glow");
            for (int i = 0; i < bolt.Length; i++)
            {
                bolt[i] = Art.Place(holder, "Lightning", Art.Dot, Vector2.zero, Vector2.one, 3300, Color.clear);
                bolt[i].sharedMaterial = Art.Paint("Glow");
            }
            foreach (var spot in FindObjectsByType<LightSpot>(FindObjectsSortMode.None))
            {
                spots.Add(spot);
                lights.Add(Light("Light of " + spot.name, spot.transform.position, spot.radius, spot.color));
            }
            // The player carries a small lantern, so plants within reach stay readable at midnight.
            lantern = Light("Lantern of the player", Vector2.zero, 2.9f, Art.ColorOf("FFDDA6"));
            for (int i = 0; i < flies.Length; i++) flies[i] = Light("Firefly", Vector2.zero, .16f, Art.ColorOf("D8FF8A"));
            for (int i = 0; i < fog.Length; i++)
                fog[i] = Art.Place(holder, "Mist", Art.Glow, Vector2.zero, new Vector2(9, 3.4f), 3100, Color.clear);
            for (int i = 0; i < falls.Length; i++)
            {
                falls[i].sprite = Art.Place(holder, "Falling", Art.Streak, Vector2.zero, Vector2.one * .1f, 3200, Color.clear);
                falls[i].at = new Vector2(Random.value, Random.value);
                falls[i].depth = Random.Range(.65f, 1.25f);
            }
            Settle();
        }

        // After a walk through the gate the new place already has its own light and weather.
        public void Settle() => Refresh(0, true);

        SpriteRenderer Cover(string name, string shader, int order, Color color)
        {
            var r = Art.Place(holder, name, Art.Dot, Vector2.zero, new Vector2(40, 24), order, color);
            r.sharedMaterial = Art.Paint(shader);
            return r;
        }

        SpriteRenderer Light(string name, Vector2 at, float radius, Color color)
        {
            var r = Art.Place(holder, name, Art.Glow, at, Vector2.one * radius * 2, 3050, color);
            r.sharedMaterial = Art.Paint("Glow");
            return r;
        }

        void OnDestroy() => Shader.SetGlobalVector(SeasonId, Vector4.zero);

        // The last tenth of a season already carries the colours of the next one.
        static Vector4 SeasonWeights(double clock)
        {
            const int length = Almanac.DaySeconds * Almanac.SeasonDays;
            float part = (float)(clock / length % 4);
            int now = (int)part;
            float blend = Mathf.SmoothStep(0, 1, (part - now - .9f) * 10);
            var w = Vector4.zero;
            if (now > 0) w[now - 1] = 1 - blend;
            if (now < 3) w[now] = blend;
            return w;
        }

        void Update()
        {
            if (farm != null) Refresh(view.Frozen ? 0 : Time.deltaTime, false);
        }

        void Refresh(float dt, bool now)
        {
            time += dt;
            var sky = farm.Sky;
            Shader.SetGlobalVector(SeasonId, SeasonWeights(farm.State.clock));
            holder.position = Vector3.zero;
            Vector2 center = view.Center, half = view.HalfView;
            var journey = farm.State.journey;
            bool above = journey.within;
            // Neither the calendar nor the sun counts above the clouds. Rain falls there only while the lightning does.
            var weather = journey.Trial ? Weather.Storm : above ? Weather.Clear : sky.Weather;
            float day = above ? .7f : sky.Daylight, dark = 1 - day;
            // One weather fades out before the next one fades in.
            if (now) { shown = weather; amount = 1; }
            else if (weather != shown) { amount -= dt * (above ? 3 : 1); if (amount <= 0) shown = weather; }
            else amount = Mathf.Min(1, amount + dt * .7f);
            var goal = Color.Lerp(Color.white, Dark, dark) * Color.Lerp(Color.white, Dusk, Mathf.Clamp01(1 - Mathf.Abs(day - .5f) * 2.4f) * .8f);
            goal *= Color.Lerp(Color.white, Mood(shown), Mathf.Clamp01(amount));
            if (above) goal = journey.Trial ? new Color(.74f, .75f, .92f) : Color.white;
            else if (journey.raid == RaidPhase.Fury) goal *= new Color(1, .66f, .66f);
            else if (journey.raid != RaidPhase.None) goal *= new Color(.92f, .76f, .90f);
            else if (journey.festival == Festival.BloodMoon) goal = new Color(.96f, .51f, .52f);
            else if (journey.festival == Festival.Invasion) goal *= new Color(.86f, .71f, .94f);
            else if (journey.festival == Festival.Bloom) goal *= new Color(.80f, 1, .92f);
            tint = now ? goal : Color.Lerp(tint, goal, 1 - Mathf.Exp(-2.5f * dt));
            night.color = Ui.Alpha(tint, 1);
            night.transform.position = center;
            for (int i = 0; i < lights.Count; i++)
            {
                float flicker = .9f + .1f * Mathf.Sin(time * 7 + i * 2.3f) * Mathf.Sin(time * 3.1f + i);
                lights[i].enabled = spots[i].enabled;
                lights[i].transform.position = spots[i].transform.position;
                lights[i].color = Ui.Alpha(spots[i].color, (spots[i].always ? Mathf.Max(.3f, dark * .75f) : dark * .72f) * flicker);
            }
            lantern.transform.position = walker.position + Vector3.up * .3f;
            lantern.color = Ui.Alpha(lantern.color, dark * (.4f + .025f * Mathf.Sin(time * 5.3f)));
            float glow = above ? 0 : dark * (sky.Season == Season.Winter || sky.Raining ? .15f : 1);
            for (int i = 0; i < flies.Length; i++)
            {
                float t = time * (.16f + i % 5 * .03f) + i * 7.7f;
                var at = new Vector2(Mathf.Repeat(i * 3.71f + Mathf.Sin(t) * 1.6f - center.x + half.x, half.x * 2) - half.x + center.x,
                    Mathf.Repeat(i * 2.33f + Mathf.Sin(t * 1.7f) * .9f - center.y + half.y, half.y * 2) - half.y + center.y);
                flies[i].transform.position = at;
                flies[i].color = Ui.Alpha(flies[i].color, glow * Mathf.Clamp01(Mathf.Sin(time * 1.9f + i * 1.3f)));
            }
            Falling(dt, center, half);
            float haze = above ? .13f : shown == Weather.Mist ? .30f * amount : shown == Weather.Snow ? .08f * amount : 0;
            for (int i = 0; i < fog.Length; i++)
            {
                float x = Mathf.Repeat(i * 5.3f + time * (.22f + .05f * i) - center.x + half.x + 5, half.x * 2 + 10) - half.x - 5;
                fog[i].transform.position = new Vector3(center.x + x, center.y - half.y + (i * 1.61f + .7f) % (half.y * 2), 0);
                fog[i].color = Ui.Alpha(above ? Art.ColorOf("C9C4F4") : Art.ColorOf("E4F4F2"), haze);
            }
            Thunder(dt, center, half);
        }

        static Color Mood(Weather w)
        {
            switch (w)
            {
                case Weather.Cloudy: return Art.ColorOf("DDE5EA");
                case Weather.Rain: return Art.ColorOf("B9CBDD");
                case Weather.Storm: return Art.ColorOf("8C9CBC");
                case Weather.Heat: return Art.ColorOf("FFF0CF");
                case Weather.Snow: return Art.ColorOf("E3ECFA");
                case Weather.Gale: return Art.ColorOf("F1F2E4");
                default: return Color.white;
            }
        }

        void Falling(float dt, Vector2 center, Vector2 half)
        {
            int count = 0;
            float speed = 0, drift = 0;
            Sprite shape = Art.Streak;
            switch (shown)
            {
                case Weather.Rain: count = 95; speed = 11; drift = -1.6f; break;
                case Weather.Storm: count = 150; speed = 14; drift = -4.2f; break;
                case Weather.Snow: count = 120; speed = 1.5f; drift = -.5f; shape = Art.Flake; break;
                case Weather.Gale: count = 46; speed = 1.1f; drift = -5.2f; shape = Art.Petal; break;
            }
            var season = farm.Sky.Season;
            var leaf = season == Season.Autumn ? Art.ColorOf("E07A2C") : season == Season.Winter ? Color.white :
                season == Season.Spring ? Art.ColorOf("FFBCC5") : Art.ColorOf("9CCB4A");
            float width = half.x * 2 + 2, height = half.y * 2 + 2;
            for (int i = 0; i < falls.Length; i++)
            {
                ref Fall f = ref falls[i];
                bool on = i < count;
                f.sprite.enabled = on;
                if (!on) continue;
                bool rain = shape == Art.Streak;
                float sway = rain ? 0 : Mathf.Sin(time * 1.7f + i) * .6f;
                f.at += new Vector2((drift + sway) * f.depth, -speed * f.depth) * dt;
                f.turn += dt * (60 + i % 7 * 40);
                f.sprite.sprite = shape;
                f.sprite.transform.position = new Vector3(center.x + Mathf.Repeat(f.at.x - center.x, width) - width / 2,
                    center.y + Mathf.Repeat(f.at.y - center.y, height) - height / 2, 0);
                f.sprite.transform.rotation = Quaternion.Euler(0, 0, rain ? Mathf.Atan2(drift, speed) * Mathf.Rad2Deg : f.turn);
                float size = rain ? .55f * f.depth : (shape == Art.Flake ? .13f : .17f) * f.depth;
                f.sprite.transform.localScale = rain ? new Vector3(.22f, size, 1) : new Vector3(size, size, 1);
                f.sprite.color = Ui.Alpha(rain ? Art.ColorOf("CFEBFF") : shape == Art.Flake ? Color.white : leaf,
                    amount * (rain ? .55f : .92f));
            }
        }

        // Without a source the head of the bolt lies outside the window.
        public void BoltAt(Vector2 at, Vector2? source = null)
        {
            var from = source ?? new Vector2(at.x + Random.Range(-1.6f, 1.6f), Mathf.Max(view.Center.y + view.HalfView.y + .5f, at.y + 3));
            Fork(from, at, 0, Trunk, .42f, .11f);
            for (int arm = 0; arm < 2; arm++)
            {
                Vector2 root = bolt[3 + 3 * arm].transform.position;
                Fork(root, root + new Vector2((arm == 0 ? 1 : -1) * Random.Range(.8f, 1.5f), -Random.Range(.7f, 1.4f)), Trunk + arm * Arm, Arm, .2f, .055f);
            }
            halo.transform.position = (from + at) / 2;
            halo.transform.rotation = Tilt(at - from);
            Art.Size(halo, new Vector2(2.4f, (from - at).magnitude * 1.5f));
            flashLeft = .5f;
            SoundBus.Play(Cue.Thunder);
        }

        static Quaternion Tilt(Vector2 way) => Quaternion.Euler(0, 0, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg - 90);

        // A broken line of thin bars from one point to the other.
        void Fork(Vector2 from, Vector2 to, int first, int count, float spread, float width)
        {
            var across = Vector2.Perpendicular((to - from).normalized);
            var start = from;
            for (int i = 0; i < count; i++)
            {
                float part = (i + 1f) / count;
                var end = i == count - 1 ? to : Vector2.Lerp(from, to, part) + across * Random.Range(-spread, spread);
                var way = end - start;
                var bar = bolt[first + i];
                bar.transform.position = (start + end) / 2;
                bar.transform.rotation = Tilt(way);
                Art.Size(bar, new Vector2(width * (1 - .4f * part), way.magnitude + width * .5f));
                start = end;
            }
        }

        void Thunder(float dt, Vector2 center, Vector2 half)
        {
            if (!farm.State.journey.within && shown == Weather.Storm && amount >= 1 && dt > 0 && (nextBolt -= dt) <= 0)
            {
                nextBolt = Random.Range(6f, 12f);
                BoltAt(OnBolt?.Invoke() ?? center);
            }
            flashLeft = Mathf.Max(0, flashLeft - dt);
            float light = flashLeft > .4f || flashLeft > .2f && flashLeft < .3f ? 1 : flashLeft;
            flash.transform.position = center;
            flash.color = flashLeft > 0 ? new Color(.75f, .82f, 1, light * .34f) : Color.clear;
            var hot = flashLeft > .2f ? new Color(.86f, .92f, 1, light) : Color.clear;
            foreach (var bar in bolt) bar.color = hot;
            halo.color = Ui.Alpha(new Color(.55f, .62f, 1), hot.a * .55f);
        }
    }
}
