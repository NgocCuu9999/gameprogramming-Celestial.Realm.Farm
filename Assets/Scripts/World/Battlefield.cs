using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    // Keeps one body in the scene for every monster in the save and shows what the battle rules decided.
    public sealed class Battlefield : MonoBehaviour
    {
        static Vector2 Door(int i) => new Vector2(Battle.Doors[i, 0], Battle.Doors[i, 1]);
        readonly List<Monster> bodies = new List<Monster>();
        GardenController game;
        PlayerMotor player;
        Farm farm;
        Monster prefab;
        GardenEffects fx;

        public IReadOnlyList<Monster> Bodies => bodies;
        public GardenController Game => game;
        public GardenEffects Effects => fx;
        ValleyLife life;
        public bool Paused => game.Paused;
        // After a bump the monsters hold back for a moment, so the player can get away.
        public bool Hunting => farm.State.grace < Battle.Grace * .55f;

        public bool InReach
        {
            get
            {
                foreach (var foe in farm.State.foes)
                    if (farm.Battle.InRange(foe, player.Position.x, player.Position.y)) return true;
                return false;
            }
        }

        public void Init(GardenController controller, Monster monster, GardenEffects effects)
        {
            game = controller;
            player = game.player;
            farm = game.Farm;
            prefab = monster;
            fx = effects;
            foreach (var foe in farm.State.foes) Embody(foe);
        }

        Monster BodyOf(Foe foe)
        {
            foreach (var body in bodies) if (body && body.Foe == foe) return body;
            return null;
        }

        public void Say(Foe foe, string line, float wait, float seconds)
        {
            var body = BodyOf(foe);
            if (body) game.Speak(body, line, wait, seconds);
        }

        // Out of the save already. The body stays a little longer to have the last word.
        public void Leave(Foe foe, float seconds)
        {
            var body = BodyOf(foe);
            if (body) body.Leave(seconds);
        }

        public void Tick()
        {
            bodies.RemoveAll(b => !b);
            // The great demons are called by the rules and only get their bodies here.
            foreach (var foe in farm.State.foes)
                if (!BodyOf(foe)) fx.Burst(Embody(foe).Position, Art.ColorOf("EB8CFD"), 26, 1.2f);
            if (farm.Battle.Assist())
            {
                if (!life) life = GetComponent<ValleyLife>();
                foreach (var hit in farm.Battle.Hits) life.Assist(new Vector2(hit.foe.x, hit.foe.y));
                Report(player.Position);
            }
            if (!farm.Battle.CanSpawn || farm.State.threatIn > 0) return;
            int doors = Battle.Doors.GetLength(0);
            var from = Door(Random.Range(0, doors));
            for (int i = 0; i < doors; i++)
                if (Vector2.Distance(from, player.Position) < 5) from = Door(i);
            Announce(farm.Battle.Spawn(from.x, from.y));
        }

        public void Challenge()
        {
            Vector2 spot = player.Position + Vector2.right * (player.Position.x > 0 ? -5 : 5);
            var foe = farm.Battle.Challenge(spot.x, spot.y);
            if (foe != null) Announce(foe);
        }

        public bool Lure(Vector2 rift)
        {
            var foe = farm.Battle.Lure(rift.x, rift.y);
            if (foe == null) return false;
            Announce(foe, "trồi lên từ Khe Yêu Khí");
            return true;
        }

        void Announce(Foe foe, string how = null)
        {
            var body = Embody(foe);
            fx.Burst(body.Position, Art.ColorOf("EB8CFD"), 22, 1);
            if (foe.boss != 0) return;
            var way = body.Position - player.Position;
            string side = Mathf.Abs(way.x) > Mathf.Abs(way.y) ? way.x > 0 ? "phía đông" : "phía tây" : way.y > 0 ? "phía bắc" : "phía nam";
            game.Tell(foe.Name + " cấp " + foe.level + " " + (how ?? "xuất hiện ở " + side) + "!", 3.2f);
        }

        Monster Embody(Foe foe)
        {
            var body = Instantiate(prefab, new Vector3(foe.x, foe.y, 0), Quaternion.identity);
            body.Init(this, player, foe);
            bodies.Add(body);
            return body;
        }

        // Swings the sword. Returns false while the arm is still tired.
        public bool Strike()
        {
            var at = player.Position;
            var outcome = farm.Battle.Strike(at.x, at.y);
            if (outcome != Outcome.Hit && outcome != Outcome.Ward) return false;
            player.Slash();
            fx.Wave(at + Vector2.up * .3f, Ui.Mint, Battle.Range);
            SoundBus.Play(Cue.Strike);
            Report(at);
            foreach (var dummy in game.Stations)
            {
                if (dummy.place != Place.Dummy || Vector2.Distance(dummy.Position, at) > Battle.Range) continue;
                dummy.Shake();
                fx.Number(dummy.Top, Ui.Number(farm.Hero.Attack), Ui.Cream, false);
            }
            return true;
        }

        public void Report(Vector2 from)
        {
            foreach (var hit in farm.Battle.Hits)
            {
                var body = BodyOf(hit.foe);
                if (!body) continue;
                fx.Number(body.Head, (hit.critical ? "Chí mạng " : "") + Ui.Number(hit.damage), hit.critical ? Ui.LightGold : Ui.Cream, hit.critical);
                fx.Burst(body.Position + Vector2.up * .4f, hit.critical ? Ui.LightGold : Ui.Mint, 7, .7f);
                body.Hurt(from, hit.killed);
                if (!hit.killed) continue;
                fx.Burst(body.Position, Ui.Gold, 24, 1.18f);
                fx.Caption(body.Position, "+" + hit.experience + " tu vi  ·  +" + hit.foe.Points + " điểm", Ui.LightGold);
                SoundBus.Play(Cue.Slay);
                string loot = "Đã trấn " + hit.foe.Name + "  ·  +" + hit.foe.Stones + " nguyên thạch";
                if (hit.crystals > 0) loot += "  ·  +" + hit.crystals + " linh tinh";
                loot += "  ·  +" + hit.cores + " yêu đan";
                if (hit.ore > 0) loot += "  ·  +" + hit.ore + " quặng";
                if (hit.foxSeed >= 0) loot += "  ·  Bạch Mi nhặt " + Herbs.All[hit.foxSeed].Name;
                if (hit.foe.boss > 0) loot += farm.Hero.AtPeak ? "  ·  +1 hương" : "  ·  +1 " + Alchemy.GatePill(farm.State.level);
                if (hit.seed >= 0) loot += "  ·  1 hạt " + Herbs.All[hit.seed].Name;
                if (hit.pill) loot += "  ·  1 đan hồi phục";
                game.Tell(loot, 3);
            }
        }

        public void Bump(Monster monster, float scale = 1, float slow = 0, bool knockback = true)
        {
            int damage = farm.Battle.Touch(monster.Foe, scale, slow);
            if (damage < 0) return;
            if (damage == 0)
            {
                fx.Number(player.Position + Vector2.up * 1.1f, "Né", Ui.Mint, true);
                return;
            }
            fx.Number(player.Position + Vector2.up * 1.1f, "-" + damage, Ui.Coral, true);
            fx.Burst(player.Position, Ui.Coral, 16, .8f);
            if (knockback) player.Push(monster.Position);
            game.landscape.Shake(.13f);
            SoundBus.Play(Cue.Bruise);
            game.Wounded();
        }

        // Called by the storm. Returns where the bolt comes down.
        public Vector2 Bolt()
        {
            if (!Paused)
            {
                int atPlant = Lineage.StrikePlant(farm.State, Lineage.LightningMark, player.Position.x, player.Position.y, 30);
                if (atPlant >= 0)
                {
                    var pos = game.map.Center(atPlant);
                    fx.Burst(pos, Ui.LightGold, 18, .74f);
                    if (!farm.State.HasFoes) return pos;
                }
            }
            if (Paused || !farm.State.HasFoes)
                return game.landscape.Center + new Vector2(Random.Range(-6f, 6f), Random.Range(-2f, 3f));
            farm.Battle.Lightning();
            var foe = farm.Battle.Hits[0].foe;
            var at = new Vector2(foe.x, foe.y);
            Report(at + Vector2.up * .5f);
            return at;
        }
    }
}
