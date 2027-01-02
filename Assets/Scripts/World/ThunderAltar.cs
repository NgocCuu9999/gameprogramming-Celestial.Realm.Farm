using UnityEngine;

namespace CelestialFarm
{
    // What can be seen above the clouds: the ring that closes around the hero, the guard that meets the bolt
    // and the pillars that light up for every bolt that was withstood. The rules are in Tribulation.
    public sealed class ThunderAltar : MonoBehaviour
    {
        [Tooltip("In the order in which they light up")] public SpriteRenderer[] pillars;
        [Tooltip("Every bolt comes from here")] public Transform eye;

        // The ring closes at a steady pace and reaches the edge of the dais in the moment from which a guard holds long enough.
        const float Touch = .5f, Pace = .95f, Squash = .56f, Above = 1.62f, Crystal = 1.72f;
        // Behind the hero, but in front of the painting.
        const int Ground = 24, Front = 3056;
        static readonly Color Calm = Art.ColorOf("CFC6FF"), Now = Art.ColorOf("FFD65A"), Exact = Art.ColorOf("B8FFF0"), Dull = new Color(.60f, .62f, .80f);
        GardenController game;
        GardenEffects fx;
        SpriteRenderer ring, zone, rim, disc, dome, charge;
        SpriteRenderer[] glows;
        Transform shelter;
        float raised, flare, turn;
        int lit;
        bool called;

        FarmState S => game.State;
        Journey J => S.journey;
        static Vector2 Hero => new Vector2(Tribulation.AltarX, Tribulation.AltarY);
        // Where the guard floats and the bolt ends.
        public static Vector2 Shield => Hero + Vector2.up * Above;

        public void Init(GardenController owner, GardenEffects effects)
        {
            game = owner;
            fx = effects;
            var floor = Holder("Around the hero", Hero, Squash);
            zone = Art.Place(floor, "Time to guard", Art.Circle, Vector2.zero, Vector2.one * 2 * Reach(Tribulation.GuardTime), Ground);
            rim = Art.Place(floor, "Edge of the dais", Art.Ring, Vector2.zero, Vector2.one * 2.1f * Reach(Tribulation.GuardTime), Ground + 1);
            ring = Art.Place(floor, "Closing ring", Art.DangerRing, Vector2.zero, Vector2.one, Ground + 2);
            shelter = Holder("Guard", Shield, .44f);
            disc = Art.Place(shelter, "Guard disc", Art.SpiritArt(2), Vector2.zero, Vector2.one * 2.5f, Front + 1);
            dome = Art.Place(transform, "Guard light", Art.Glow, Vector2.zero, Vector2.one, Front);
            dome.transform.position = Hero + Vector2.up * .75f;
            Art.Size(dome, new Vector2(2.9f, 3.1f));
            charge = Art.Place(transform, "Gathering lightning", Art.Glow, Vector2.zero, Vector2.one, Front);
            charge.transform.position = eye.position;
            dome.sharedMaterial = charge.sharedMaterial = Art.Paint("Glow");
            glows = new SpriteRenderer[pillars.Length];
            for (int i = 0; i < pillars.Length; i++)
            {
                glows[i] = Art.Place(pillars[i].transform, "Crystal light", Art.Glow, Vector2.up * Crystal, Vector2.one * 2.2f, Front, Color.clear);
                glows[i].sharedMaterial = Art.Paint("Glow");
            }
            Tick(0);
        }

        Transform Holder(string title, Vector2 at, float squash)
        {
            var holder = new GameObject(title).transform;
            holder.SetParent(transform, false);
            holder.position = at;
            holder.localScale = new Vector3(1, squash, 1);
            return holder;
        }

        static float Reach(float seconds) => Touch + Pace * seconds;

        // Pillars that burn after this many bolts.
        int Lights(int overcome, int bolts) => Mathf.CeilToInt((float)pillars.Length * overcome / bolts);

        public void Tick(float dt)
        {
            turn += dt;
            if (J.Trial) lit = Lights(J.trialRound - (J.trialHit ? 0 : 1), game.Farm.Tribulation.Bolts);
            else if (!J.within) lit = 0;
            for (int i = 0; i < pillars.Length; i++)
            {
                bool on = i < lit;
                pillars[i].color = Color.Lerp(pillars[i].color, on ? Color.white : Dull, dt > 0 ? dt * 6 : 1);
                glows[i].color = Ui.Alpha(Exact, on ? .62f + .16f * Mathf.Sin(turn * 5 + i * 1.3f) : 0);
            }
            Ring();
            Guard(dt);
        }

        void Ring()
        {
            var trial = game.Farm.Tribulation;
            bool gathering = trial.Gathering, waiting = J.within && trial.Ready;
            float left = J.trialTimer;
            bool now = trial.Closing, exact = now && left <= Tribulation.Precise;
            if (now && !called) SoundBus.Play(Cue.Gather);
            called = now;
            ring.enabled = gathering;
            zone.enabled = rim.enabled = gathering || waiting;
            charge.enabled = gathering;
            if (waiting)
            {
                // The dais itself invites the hero to step onto it.
                float pulse = .5f + .5f * Mathf.Sin(turn * 3.2f);
                zone.color = Ui.Alpha(Now, .05f + .10f * pulse);
                rim.color = Ui.Alpha(Now, .45f + .40f * pulse);
                return;
            }
            if (!gathering) return;
            bool held = J.guard > 0;
            var tone = held || exact ? Exact : now ? Now : Calm;
            Art.Size(ring, Vector2.one * 2.1f * Reach(left));
            ring.transform.localRotation = Quaternion.Euler(0, 0, turn * 24);
            ring.color = Ui.Alpha(tone, Mathf.Clamp01((3.4f - left) * 1.6f));
            zone.color = Ui.Alpha(tone, now ? .34f : .10f);
            rim.color = Ui.Alpha(now ? tone : Now, now ? 1 : .55f);
            float power = 1 - Mathf.Clamp01(left / 2.6f);
            Art.Size(charge, new Vector2(3.4f + 5 * power, 1.9f + 2.6f * power) * (1 + .07f * Mathf.Sin(turn * 31)));
            charge.color = Ui.Alpha(now ? Color.white : Calm, .25f + .7f * power);
        }

        void Guard(float dt)
        {
            bool up = J.Trial && J.guard > 0;
            flare = Mathf.Max(0, flare - dt * 2.4f);
            raised = Mathf.MoveTowards(raised, up || flare > .35f ? 1 : 0, dt * (up ? 11 : 5));
            disc.enabled = dome.enabled = raised > 0;
            if (!disc.enabled) return;
            shelter.localScale = new Vector3(1, .44f, 1) * ((.55f + .45f * raised) * (1 + .22f * flare));
            disc.transform.localRotation = Quaternion.Euler(0, 0, -turn * 95);
            disc.color = Ui.Alpha(Color.Lerp(Color.white, Now, flare * .5f), raised);
            dome.color = Ui.Alpha(Color.Lerp(Ui.Mint, Now, flare), raised * (.34f + .5f * flare));
        }

        // The bolt has come down. Nothing of this decides anything any more.
        public void Strike(SkyEffects sky, Block block)
        {
            bool open = block == Block.None;
            var at = open ? Hero + Vector2.up * .75f : Shield;
            sky.BoltAt(at, eye.position);
            if (open)
            {
                fx.Burst(Hero + Vector2.up * .4f, Ui.Coral, 26, 1.3f);
                fx.Wave(Hero, Ui.Coral, 1.7f);
                return;
            }
            flare = 1;
            bool perfect = block == Block.Perfect;
            fx.Burst(at, perfect ? Ui.LightGold : Ui.Mint, perfect ? 44 : 26, perfect ? 1.9f : 1.3f);
            fx.Burst(at, Art.ColorOf("CFE0FF"), 18, 1.6f);
            fx.Wave(at, perfect ? Ui.LightGold : Ui.Mint, perfect ? 2.6f : 1.8f);
        }

        // Another pillar takes up the light of the bolt.
        public void Kindle(int overcome, int bolts)
        {
            int before = lit;
            lit = Lights(overcome, bolts);
            for (int i = before; i < lit; i++) fx.Burst((Vector2)pillars[i].transform.position + Vector2.up * Crystal * pillars[i].transform.localScale.y, Exact, 12, .8f);
        }

        public void Darken() => lit = 0;
    }
}
