using UnityEngine;

namespace CelestialFarm
{
    // Intent is separate from the body. A warning locks the aim before damage, so a player can dodge it.
    public sealed class MonsterIntent
    {
        enum MoveKind { Pursue, Spark, Tide, Poison, Dive, Quake, Sap, Ice, Web, Volley, Charge, Drain }
        readonly Monster body;
        readonly Battlefield field;
        readonly Foe foe;
        readonly MoveKind style;
        readonly Transform effects;
        readonly SpriteRenderer warning, border;
        readonly SpriteRenderer[] shots = new SpriteRenderer[3];
        readonly Vector2[] velocity = new Vector2[3];
        Vector2 locked, origin, rush;
        float cast, lifespan, dash, radius, poisonTime;
        int plant = -1;
        bool aimedAtPlant;
        Color tint;

        public MonsterIntent(Monster owner, Battlefield battle)
        {
            body = owner;
            field = battle;
            foe = owner.Foe;
            style = (MoveKind)foe.species;
            // These stay in world coordinates even when the caster is knocked back.
            effects = new GameObject("Attack · " + foe.Name).transform;
            effects.SetParent(battle.transform, false);
            warning = Art.Place(effects, "Warning", Art.Circle, Vector2.zero, Vector2.one, 110);
            border = Art.Place(effects, "Warning rim", Art.DangerRing, Vector2.zero, Vector2.one, 1530);
            for (int i = 0; i < shots.Length; i++)
                shots[i] = Art.Place(effects, "Projectile", Art.Circle, Vector2.zero, Vector2.one * .3f, 1510);
            Hide();
        }

        public void Dispose()
        {
            if (effects) Object.Destroy(effects.gameObject);
        }

        public void Hide()
        {
            warning.enabled = border.enabled = false;
            foreach (var shot in shots) shot.enabled = false;
        }

        bool Ranged => style == MoveKind.Spark || style == MoveKind.Volley || style == MoveKind.Web;
        bool Rush => style == MoveKind.Dive || style == MoveKind.Charge;

        public Vector2 Move(Vector2 hero, float speed, float dt)
        {
            Vector2 at = body.Position;
            if (style == MoveKind.Pursue) return Vector2.MoveTowards(at, hero, dt * speed);
            if (foe.boss > 0 && !foe.enraged && foe.health <= foe.MaxHealth / 2)
            {
                foe.enraged = true;
                field.Effects.Burst(at, Ui.Coral, 28, 1.2f);
                field.Game.Tell(foe.Name + " cuồng nộ! Hãy tránh vùng đỏ.");
            }
            if (foe.enraged) speed *= 1.5f;
            if (lifespan > 0) Fly(hero, dt);
            if (poisonTime > 0)
            {
                poisonTime -= dt;
                if ((hero - locked).sqrMagnitude < radius * radius)
                    field.Bump(body, .44f, .48f, false);
                if (poisonTime <= 0) Hide();
            }
            if (dash > 0)
            {
                dash -= dt;
                if (style == MoveKind.Charge) field.Effects.Burst(at, Ui.LightGold, 1, .24f);
                return at + rush * (dt * (style == MoveKind.Dive ? 10 : 13));
            }
            if (cast > 0)
            {
                cast -= dt;
                warning.transform.position = border.transform.position = locked;
                border.transform.Rotate(0, 0, 40 * dt);
                warning.color = Ui.Alpha(tint, .23f + Mathf.PingPong(cast * 1.4f, .18f));
                if (cast <= 0) Release(hero);
                return at;
            }
            if (!field.Hunting) return at;
            foe.special = Mathf.Max(0, foe.special - dt);
            float distance = (hero - at).magnitude;
            if ((style == MoveKind.Sap || style == MoveKind.Drain) && foe.special <= 0 && distance > 2.1f)
            {
                plant = NearestPlant(at);
                if (plant >= 0)
                {
                    Vector2 target = field.Game.map.Center(plant);
                    if ((target - at).sqrMagnitude > 1.3f) return Vector2.MoveTowards(at, target, dt * speed);
                    Prepare(target, true);
                    return at;
                }
            }
            if (distance < (Ranged || Rush ? 5.8f : style == MoveKind.Quake ? 2.5f : 4.2f) &&
                foe.special <= 0 && lifespan <= 0 && poisonTime <= 0)
            {
                Prepare(style == MoveKind.Quake || style == MoveKind.Tide ? at : hero, false);
                return at;
            }
            if (Ranged && distance > 2.6f && distance < 4.45f) return at;
            return Vector2.MoveTowards(at, hero, dt * speed);
        }

        int NearestPlant(Vector2 at)
        {
            float distance = 30;
            int best = -1;
            for (int i = 0; i < field.Game.State.OpenPlots; i++)
            {
                if (!field.Game.Farm.Field.Edible(i)) continue;
                float d = (field.Game.map.Center(i) - at).sqrMagnitude;
                if (d < distance) { best = i; distance = d; }
            }
            return best;
        }

        void Prepare(Vector2 target, bool crop)
        {
            origin = body.Position;
            locked = target;
            aimedAtPlant = crop;
            radius = Ranged || Rush ? .57f : style == MoveKind.Quake || style == MoveKind.Tide ? 2.18f : 1.25f;
            if (foe.boss != 0 && !Ranged) radius *= 1.28f;
            cast = (Ranged ? .6f : Rush ? .74f : 1.15f) * (foe.enraged ? .82f : 1);
            tint = style == MoveKind.Ice ? Art.ColorOf("6EEAFF") : style == MoveKind.Poison ? Art.ColorOf("C582FF") : Ui.Coral;
            warning.enabled = border.enabled = true;
            warning.transform.position = border.transform.position = locked;
            warning.transform.localScale = Vector3.one * (radius * 2);
            warning.color = Ui.Alpha(tint, .25f);
            border.transform.localScale = Vector3.one * (radius * 2.1f);
            border.color = tint;
        }

        void Release(Vector2 hero)
        {
            foe.special = (foe.boss > 0 ? (foe.enraged ? 1.75f : 2.45f) : style == MoveKind.Poison ? 5.5f : 3.65f);
            warning.enabled = border.enabled = false;
            if (Ranged)
            {
                lifespan = 2.3f;
                int count = style == MoveKind.Volley || foe.boss > 0 ? 3 : 1;
                Vector2 toward = (locked - origin).normalized;
                if (toward.sqrMagnitude < .001f) toward = Vector2.right;
                for (int i = 0; i < count; i++)
                {
                    float spread = i == 0 ? 0 : i == 1 ? -24 : 24;
                    velocity[i] = (Vector2)(Quaternion.Euler(0, 0, spread) * toward) * (foe.enraged ? 5.55f : 4.1f);
                    shots[i].enabled = true;
                    shots[i].transform.position = origin;
                    shots[i].sprite = style == MoveKind.Web ? Art.SpiritArt(45) : style == MoveKind.Spark ? Art.Symbol(Glyph.Heat) : Art.SpiritArt(46);
                    shots[i].transform.localScale = Vector3.one * .56f;
                }
                return;
            }
            if (Rush)
            {
                dash = .46f;
                rush = (locked - origin).normalized;
                return;
            }
            if (style == MoveKind.Poison)
            {
                poisonTime = 2.65f;
                warning.enabled = border.enabled = true;
                warning.color = Ui.Alpha(tint, .49f);
            }
            field.Effects.Burst(locked, tint, 15, radius * .5f);
            field.Effects.Wave(locked, tint, radius);
            if (aimedAtPlant && field.Game.Farm.Field.Bite(plant))
            {
                foe.health = Mathf.Min(foe.MaxHealth, foe.health + foe.MaxHealth / 20);
                field.Effects.Caption(locked, "Hút linh khí", Ui.Coral);
            }
            if ((hero - locked).sqrMagnitude > radius * radius) return;
            int before = field.Game.State.health;
            field.Bump(body, style == MoveKind.Quake ? 1.35f : .87f, style == MoveKind.Ice ? 2 : style == MoveKind.Tide ? 1.2f : 0);
            if (style == MoveKind.Drain && before > field.Game.State.health)
                foe.health = Mathf.Min(foe.MaxHealth, foe.health + foe.MaxHealth / 15);
        }

        void Fly(Vector2 hero, float dt)
        {
            lifespan -= dt;
            for (int i = 0; i < shots.Length; i++)
            {
                var shot = shots[i];
                if (!shot.enabled) continue;
                if (lifespan <= 0) { shot.enabled = false; continue; }
                Vector2 at = (Vector2)shot.transform.position + velocity[i] * dt;
                shot.transform.position = at;
                shot.transform.Rotate(0, 0, dt * 210);
                if ((hero - at).sqrMagnitude > .42f * .42f) continue;
                shot.enabled = false;
                field.Bump(body, .84f, style == MoveKind.Web ? 2.3f : 0, false);
            }
        }
    }
}
