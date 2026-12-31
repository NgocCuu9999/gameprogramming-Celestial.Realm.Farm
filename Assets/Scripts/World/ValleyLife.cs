using UnityEngine;

namespace CelestialFarm
{
    // World-space companions, visitors and formations. The positions all come from the same tilemap as the crops.
    public sealed class ValleyLife : MonoBehaviour
    {
        static readonly Color[] Palette = { Art.ColorOf("FF8959"), Art.ColorOf("75DFFF"), Art.ColorOf("A1FB7D"),
            Art.ColorOf("BC9FFF"), Art.ColorOf("FFE478"), Art.ColorOf("72FFD4") };
        public static readonly Vector2 Meteor = new Vector2(Phenomena.MeteorX, Phenomena.MeteorY);
        // The stone falls along this line and needs this long.
        static readonly Vector2 Sky = new Vector2(7, 9.5f);
        const float Drop = 1.05f, Lying = .48f;
        public static readonly Vector2 StoneTop = Meteor + Vector2.up * 1.02f;
        // Above the night tint and the lanterns, so a warning is never darkened by the storm.
        const int Warning = 3060;
        GardenController game;
        GardenEffects fx;
        FarmState S => game.State;
        Journey J => S.journey;
        SpriteRenderer stone, tail, crater, nimbus, clone, sword, shield, strike, trail, hazard, nextRing, skyMark;
        readonly SpriteRenderer[] pets = new SpriteRenderer[6], shadows = new SpriteRenderer[6],
            seals = new SpriteRenderer[Arrays.Lines], links = new SpriteRenderer[Arrays.Lines], motes = new SpriteRenderer[Arrays.Lines],
            blades = new SpriteRenderer[3], beams = new SpriteRenderer[Beds.Count];
        readonly Vector2[] start = new Vector2[Arrays.Lines], end = new Vector2[Arrays.Lines];
        float nextSpark, summon, fall, welling;

        public Residents People { get; private set; }
        public bool MeteorLanded => stone.enabled && fall <= 0;

        public void Init(GardenController owner, GardenEffects effects)
        {
            game = owner;
            fx = effects;
            for (int i = 0; i < 6; i++)
            {
                shadows[i] = Render("Pet shade", Art.Shadow, Vector2.zero, .62f, 25);
                shadows[i].transform.localScale = new Vector3(.62f, .2f, 1);
                shadows[i].color = Ui.Alpha(Ui.Deep, .55f);
                pets[i] = Render(Companions.Names[i], Art.SpiritArt(2 * i), game.player.Position, .86f, 501);
            }
            People = new Residents(J, transform);
            for (int i = 0; i < Arrays.Lines; i++)
            {
                start[i] = game.map.Center(Arrays.At(i, 0));
                end[i] = game.map.Center(Arrays.At(i, 2));
                Vector2 mid = (start[i] + end[i]) * .5f, delta = end[i] - start[i];
                seals[i] = Render("Formation " + i, Art.SpiritArt(40), mid, 1.6f, 29);
                links[i] = Art.Place(transform, "Meridian", Art.Capsule, mid, new Vector2(delta.magnitude + .74f, .082f), 28);
                links[i].transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
                motes[i] = Render("Qi", Art.Sparkle, mid, .3f, 1901);
            }
            for (int i = 0; i < beams.Length; i++)
            {
                beams[i] = Art.Place(transform, "Spirit light", Art.Glow, game.map.Center(i) + Vector2.up * .72f, new Vector2(1.5f, 3), 3048);
                beams[i].sharedMaterial = Art.Paint("Glow");
            }
            crater = Art.Place(transform, "Crater", Art.Shadow, Meteor, new Vector2(1.9f, .72f), 16, Ui.Alpha(Art.ColorOf("33202E"), .72f));
            stone = Render("Meteor", Art.SpiritArt(35), Meteor + Vector2.up * Lying, 1.14f, Art.Depth(Meteor.y));
            tail = Art.Place(transform, "Meteor tail", Art.Glow, Meteor, new Vector2(1.25f, 5.6f), 1819, Art.ColorOf("FF9A5A"));
            tail.sharedMaterial = Art.Paint("Glow");
            tail.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(Sky.y, Sky.x) * Mathf.Rad2Deg - 90);
            stone.enabled = tail.enabled = false;
            nimbus = Render("Familiar light", Art.Glow, Vector2.zero, 1.95f, 18);
            nimbus.color = Ui.Alpha(Ui.Mint, .45f);
            clone = Render("Clone", Art.Hero(0, 0), game.player.Position, .9f, 501);
            clone.color = Ui.Alpha(Ui.Mint, .67f);
            sword = Render("Flight", Art.SpiritArt(18), Vector2.zero, 1.6f, 499);
            shield = Render("Shield", Art.Ring, Vector2.zero, 1.93f, 701);
            strike = Render("Companion attack", Art.SpiritArt(39), Vector2.zero, 1.37f, 1800);
            trail = Render("Flight trail", Art.Glow, Vector2.zero, 1.7f, 28);
            trail.color = Ui.Alpha(Ui.Mint, .7f);
            for (int i = 0; i < 3; i++) blades[i] = Render("Spirit blade", Art.SpiritArt(18), Vector2.zero, .8f, 701);
            hazard = Render("Tribulation target", Art.Circle, Vector2.zero, 1, Warning);
            nextRing = Render("Tribulation rim", Art.DangerRing, Vector2.zero, 1, Warning + 1);
            skyMark = Render("Tribulation timer", Art.DangerRing, Vector2.zero, 1, Warning + 2);
            Tick(0);
        }

        SpriteRenderer Render(string title, Sprite sprite, Vector2 position, float size, int order) =>
            Art.Place(transform, title, sprite, position, Vector2.one * size, order);

        public void Tick(float dt)
        {
            float t = S.played;
            Vector2 at = game.player.Position;
            Pets(at, t, dt);
            People.Tick(at, t);
            Fall(dt);
            if ((nextSpark -= dt) <= 0)
            {
                nextSpark = .42f;
                Sparks();
            }
            Formations(t);
            Bloom(t, dt);
            Powers(at, t, dt);
            Trial(t);
        }

        void Pets(Vector2 at, float t, float dt)
        {
            int slot = 0;
            for (int i = 0; i < pets.Length; i++)
            {
                var pet = pets[i];
                bool on = J.With((Spirit)i);
                pet.enabled = shadows[i].enabled = on;
                if (!on) continue;
                int level = Companions.Level(S, (Spirit)i);
                float phase = t * 4.6f + i * 2;
                float h = i == 5 || i == 4 || i == 1 ? .62f : .36f;
                var aim = at + new Vector2(slot == 0 ? -.86f : slot == 1 ? .91f : 0, slot == 2 ? 1.02f : -.1f);
                Vector2 p = shadows[i].transform.position;
                p = (p - aim).sqrMagnitude > 9 || dt == 0 ? aim : Vector2.Lerp(p, aim, 1 - Mathf.Exp(-7 * dt));
                shadows[i].transform.position = p;
                pet.transform.position = p + new Vector2(0, h + .08f * Mathf.Sin(phase));
                pet.flipX = p.x < at.x;
                pet.sprite = Art.SpiritArt(level == 9 ? 12 + i : i * 2 + (Mathf.Sin(phase) > 0 ? 0 : 1));
                pet.transform.localScale = Vector3.one * ((i == 5 ? .67f : .83f) + .034f * level);
                pet.sortingOrder = Art.Depth(p.y);
                slot++;
            }
        }

        // The stone comes down when the event begins. A garden loaded in the middle of it finds the stone on the ground.
        void Fall(float dt)
        {
            bool here = game.Farm.Events.Meteor;
            if (here && !stone.enabled && dt > 0) fall = Drop;
            else if (!here) fall = 0;
            stone.enabled = here;
            bool flying = fall > 0;
            if (flying)
            {
                fall = Mathf.Max(0, fall - dt);
                flying = fall > 0;
                if (!flying) Land();
            }
            tail.enabled = flying;
            crater.enabled = here && !flying;
            var way = Sky * (fall / Drop);
            stone.transform.position = Meteor + Vector2.up * Lying + way;
            stone.transform.localRotation = Quaternion.Euler(0, 0, fall * 260);
            stone.sortingOrder = flying ? 1820 : Art.Depth(Meteor.y);
            tail.transform.position = (Vector2)stone.transform.position + Sky.normalized * 1.9f;
        }

        void Land()
        {
            fx.Burst(Meteor, Ui.Coral, 34, 1.7f);
            fx.Burst(Meteor, Ui.LightGold, 22, 1.1f);
            fx.Wave(Meteor, Ui.Coral, 3.1f);
            game.landscape.Shake(.17f);
            SoundBus.Play(Cue.Thunder);
        }

        void Sparks()
        {
            if (MeteorLanded) fx.Burst(Meteor, Ui.Coral, 6, .45f);
            if (People.Here(Residents.Beast)) fx.Burst(People.Head(Residents.Beast), Ui.LightGold, 5, .25f);
            if (J.festival == Festival.Trader) fx.Burst(People.Head(0), Ui.LightGold, 2, .3f);
            bool bloom = J.festival == Festival.Bloom, moon = J.festival == Festival.BloodMoon;
            if (!bloom && !moon) return;
            // Qi rises from every plant during the bloom. Under the red moon only watered ones catch the light.
            for (int i = 0; i < S.OpenPlots; i++)
            {
                var plot = S.plots[i];
                var center = game.map.Center(i);
                if (plot.kind < 0 || moon && !plot.watered || Random.value > .45f || !game.landscape.Sees(center, 0)) continue;
                if (bloom) fx.Rise(center, Random.value < .3f ? Ui.LightGold : Ui.Mint, 2, .5f);
                else fx.Burst(center, Ui.Coral, 2, .55f);
            }
            if (!bloom) return;
            // A little of it comes out of the paths and the grass as well.
            Vector2 view = game.landscape.Center, half = game.landscape.HalfView;
            for (int i = 0; i < 7; i++)
                fx.Rise(view + new Vector2(Random.Range(-half.x, half.x), Random.Range(-half.y, half.y)), Ui.Mint, 1, 0);
        }

        // Light stands on every plant for as long as the spirit of the valley wells up.
        void Bloom(float t, float dt)
        {
            welling = Mathf.MoveTowards(welling, J.festival == Festival.Bloom ? 1 : 0, dt * 1.3f);
            for (int i = 0; i < beams.Length; i++)
            {
                beams[i].enabled = welling > 0 && i < S.OpenPlots && S.plots[i].kind >= 0;
                if (beams[i].enabled) beams[i].color = Ui.Alpha(Palette[(int)Formation.Life], welling * (.34f + .12f * Mathf.Sin(t * 2.3f + i * 1.7f)));
            }
        }

        void Formations(float t)
        {
            for (int i = 0; i < Arrays.Lines; i++)
            {
                int k = Arrays.Pattern(S, i);
                bool visible = k >= 0;
                seals[i].enabled = links[i].enabled = motes[i].enabled = visible;
                if (!visible) continue;
                var hue = Palette[k];
                var seal = seals[i];
                seal.sprite = Art.SpiritArt(40 + k);
                float flare = k == (int)Formation.Fire || k == (int)Formation.Thunder ? J.arrayPower : 0;
                seal.transform.localRotation = Quaternion.Euler(0, 0, t * 21 + 240 * flare);
                seal.transform.localScale = Vector3.one * (1.6f + 1.15f * flare);
                seal.color = Ui.Alpha(Color.white, .64f + .14f * Mathf.Sin(t * 4));
                links[i].color = Color.Lerp(Ui.Alpha(hue, .84f), Ui.LightGold, flare);
                motes[i].transform.position = Vector2.Lerp(start[i], end[i], Mathf.PingPong(t * .69f, 1));
                motes[i].color = hue;
            }
        }

        void Powers(Vector2 at, float t, float dt)
        {
            nimbus.enabled = J.fusion > 0 || J.techniqueTime > 0;
            nimbus.transform.position = at + Vector2.up * .31f;
            clone.enabled = J.copy > 0;
            if (clone.enabled)
            {
                clone.transform.position = at + new Vector2(1.2f, .31f);
                clone.sprite = game.player.bodyArt.sprite;
                clone.flipX = game.player.bodyArt.flipX;
            }
            sword.enabled = trail.enabled = J.mounted;
            if (J.mounted)
            {
                sword.transform.position = at + Vector2.up * .17f;
                sword.transform.localRotation = Quaternion.Euler(0, 0, -40);
                sword.sortingOrder = Art.Depth(at.y) - 1;
                trail.transform.position = at;
            }
            shield.enabled = J.petGuard > 0 || J.spectral > 0 || J.fusion > 0;
            if (shield.enabled)
            {
                shield.transform.position = at + Vector2.up * .5f;
                shield.color = Ui.Alpha(Ui.Mint, .65f + .15f * Mathf.Sin(5 * t));
            }
            for (int i = 0; i < blades.Length; i++)
            {
                blades[i].enabled = J.blades > 0;
                if (!blades[i].enabled) continue;
                var spin = Quaternion.Euler(0, 0, i * 120 + 170 * t);
                blades[i].transform.position = (Vector3)(at + Vector2.up * .5f) + spin * Vector3.right * 1.17f;
                blades[i].transform.rotation = spin;
            }
            strike.enabled = (summon -= dt) > 0;
            if (strike.enabled) strike.transform.rotation = Quaternion.Euler(0, 0, summon * 850);
        }

        void Trial(float t)
        {
            hazard.enabled = nextRing.enabled = skyMark.enabled = J.Trial && !J.trialHit;
            if (!hazard.enabled) return;
            hazard.transform.position = nextRing.transform.position = skyMark.transform.position = new Vector2(J.strikeX, J.strikeY);
            float radius = game.Farm.Ascension.Radius;
            float charge = Mathf.Clamp01(J.trialTimer / game.Farm.Ascension.Warning);
            hazard.transform.localScale = Vector3.one * (radius * 2);
            nextRing.transform.localScale = Vector3.one * (radius * 2.1f);
            skyMark.transform.localScale = Vector3.one * (radius * 2.1f * charge);
            hazard.color = Ui.Alpha(Art.ColorOf("FF4B3E"), .16f + .26f * (1 - charge));
            nextRing.transform.localRotation = Quaternion.Euler(0, 0, 42 * t);
            nextRing.color = Art.ColorOf("FF6255");
            skyMark.color = Ui.LightGold;
        }

        public void Assist(Vector2 at)
        {
            strike.transform.position = at + Vector2.up * .5f;
            summon = .28f;
            fx.Burst(at, J.With(Spirit.Phoenix) ? Ui.Coral : Ui.Mint, 12, .78f);
        }

        public bool StoneAt(Vector2 point) => MeteorLanded && Vector2.Distance(point, stone.transform.position) < .5f;

        // The companion under the mouse, or -1.
        public int PetAt(Vector2 point)
        {
            for (int i = 0; i < pets.Length; i++)
                if (pets[i].enabled && Vector2.Distance(point, pets[i].transform.position) < .38f) return i;
            return -1;
        }
    }
}
