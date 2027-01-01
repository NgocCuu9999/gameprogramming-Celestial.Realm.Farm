using System;
using System.Collections.Generic;

namespace CelestialFarm
{
    public enum FoeRank { Young, Common, Elite, Chief, King }

    // Shape and temper of one kind of monster. Strength is relative to an ordinary monster of the same level.
    public sealed class Breed
    {
        public readonly string Name;
        public readonly float Health, Attack, Speed;
        public readonly Season Season;
        public readonly bool Night;
        public readonly int From;

        Breed(string name, float health, float attack, float speed, int from, Season season = Season.Any, bool night = false)
        {
            Name = name;
            Health = health;
            Attack = attack;
            Speed = speed;
            From = from;
            Season = season;
            Night = night;
        }

        public static readonly Breed[] All =
        {
            new Breed("Yêu Linh", 1, 1, 1, 1), new Breed("Hỏa Linh", .85f, 1.2f, 1.05f, 3, Season.Summer),
            new Breed("Thủy Yêu", 1.15f, .85f, .9f, 1, Season.Spring), new Breed("Độc Thiềm", 1.1f, .95f, .8f, 2),
            new Breed("Huyết Bức", .7f, 1, 1.45f, 4, Season.Any, true), new Breed("Thạch Quỷ", 1.8f, 1, .55f, 8),
            new Breed("Mộc Yêu", 1.4f, .9f, .65f, 6, Season.Spring), new Breed("Băng Phách", .95f, 1.1f, 1, 3, Season.Winter),
            new Breed("Hắc Thù", .9f, 1.05f, 1.2f, 10), new Breed("Cốt Yêu", .9f, 1.15f, 1, 12, Season.Autumn, true),
            new Breed("Lôi Thú", 1.05f, 1.2f, 1.3f, 16), new Breed("Yêu Hoa", 1.2f, 1.05f, .6f, 14, Season.Summer)
        };
    }

    [Serializable]
    public sealed class Foe
    {
        static readonly string[] Titles = { "Ấu ", "", "Tinh Anh ", "Thủ Lĩnh ", "Yêu Vương " };
        static readonly float[] HealthBy = { .6f, 1, 1.8f, 3.2f, 6 }, AttackBy = { .7f, 1, 1.25f, 1.5f, 1.9f }, RewardBy = { .6f, 1, 2.2f, 4.5f, 10 };
        public int species, rank, level, health, boss;
        // A great demon of a raid: 1 for the pack, 2 for its leader. After the assault they are furious.
        public int raid;
        public float special;
        public bool enraged, fury;
        public static readonly string[] Lords = { "", "Cổ Mộc Vương", "Xích Diệm Hầu", "Bạch Cốt Tướng", "Hàn Sương Chủ" };
        public float vigour = 1, x, y;
        public bool night;

        public Breed Breed => Breed.All[species];
        public FoeRank Rank => (FoeRank)rank;
        public string Name => boss > 0 ? Lords[boss] : (raid == 2 ? "Vạn Niên " : raid == 1 ? "Thiên Niên " : Titles[rank]) + Breed.Name;
        float Might => vigour * (night ? 1.2f : 1);
        public int MaxHealth => (int)((135 + 24 * (level - 1)) * Breed.Health * HealthBy[rank] * Might);
        public int Attack => (int)((58 + 5.2f * (level - 1)) * Breed.Attack * AttackBy[rank] * Might * (fury ? Raid.Rage : 1));
        public float Speed => Math.Min(2.6f, (.95f + .004f * level) * Breed.Speed * (rank == 4 ? .85f : 1));
        public float Size => boss > 0 ? 1.82f : 1 + .14f * (rank - 1);
        float Reward => RewardBy[rank] * (night ? 1.25f : 1);
        public int Experience => (int)((6 + .9f * level) * (1 + level / 60f) * Reward);
        public int Points => (int)((20 + 3 * level) * Reward);
        public int Stones => (int)((3 + .8f * level) * (1 + level / 60f) * Reward);

        public bool Valid => boss >= 0 && boss <= 4 && raid >= 0 && raid <= 2 && special >= 0 && special < 30 && species >= 0 && species < Breed.All.Length && rank >= 0 && rank < 5 && level > 0 &&
            level <= Cultivator.MaxLevel + 5 && vigour >= .5f && vigour <= 1.5f && health > 0 && health <= MaxHealth * 1.01f + 1 &&
            Math.Abs(x) <= 20 && Math.Abs(y) <= 12;
    }

    public struct Hit
    {
        public Foe foe;
        public int damage, seed, foxSeed, experience, cores, ore, crystals, bonus;
        public bool critical, killed, pill;
    }

    // Monsters come after the first harvest. Their level follows the player and their rank is rolled each time.
    public sealed class Battle
    {
        public const float Range = 2.35f, Grace = 1.2f;
        // The rift, the bamboo grove and the two southern gates.
        public static readonly float[,] Doors = { { 10.5f, -4.4f }, { -11.7f, -3.2f }, { 2.4f, -6.1f }, { -6.4f, -6.1f } };
        readonly FarmState s;
        readonly Cultivator hero;
        readonly Almanac sky;
        public readonly List<Hit> Hits = new List<Hit>();
        // Nobody new comes while the interface is hidden and the player only watches the garden. Not part of the save.
        public bool Quiet { get; set; }

        public Battle(FarmState state, Cultivator cultivator, Almanac almanac)
        {
            s = state;
            hero = cultivator;
            sky = almanac;
        }

        public int Limit => (s.level < 6 ? 1 : s.level < 30 ? 2 : 3) + (s.level >= 15 && sky.Night ? 1 : 0);
        public float SpawnDelay => Math.Max(22, 30 - .08f * s.level) * (sky.Night ? .7f : 1);
        Journey J => s.journey;
        public bool BossActive => s.foes.Exists(foe => foe.boss > 0);
        public bool CanSpawn => !Quiet && s.harvests > 0 && !J.Trial && s.foes.Count < Limit && !BossActive &&
            J.raid == RaidPhase.None && !Raid.Due(s);
        public int CurrentSeason => sky.Day / Almanac.SeasonDays;
        public bool CanDuel => s.IsPlaying && !s.HasFoes && s.level >= 5 && !J.Trial && J.raid == RaidPhase.None && J.seasonChallenge != CurrentSeason;

        public Foe Challenge(float x, float y)
        {
            if (!CanDuel) return null;
            int season = (int)sky.Season;
            var foe = new Foe {
                x = x, y = y, species = new[] { 6, 1, 9, 7 }[season], boss = season + 1, rank = (int)FoeRank.King,
                level = s.level, vigour = 1.05f, special = 1.5f
            };
            foe.health = foe.MaxHealth;
            s.foes.Add(foe);
            return foe;
        }

        public void Tick(float seconds)
        {
            s.wardCooldown = Math.Max(0, s.wardCooldown - seconds);
            s.grace = Math.Max(0, s.grace - seconds);
            J.assistWait = Math.Max(0, J.assistWait - seconds);
            J.arrayWait = Math.Max(0, J.arrayWait - seconds);
            J.arrayPower = Math.Max(0, J.arrayPower - seconds);
            J.snare = Math.Max(0, J.snare - seconds);
            if (CanSpawn) s.threatIn = Math.Max(0, s.threatIn - seconds);
        }

        public Foe Spawn(float x, float y, FoeRank? rank = null)
        {
            int roll = s.Dice(100);
            var r = rank ?? (roll < 22 ? FoeRank.Young : roll < 65 ? FoeRank.Common : roll < 87 ? FoeRank.Elite :
                roll < 97 ? FoeRank.Chief : FoeRank.King);
            if (r == FoeRank.King && s.level < 12) r = FoeRank.Chief;
            if (r == FoeRank.Chief && s.level < 5) r = FoeRank.Elite;
            if (r == FoeRank.Elite && s.level < 2) r = FoeRank.Common;
            var foe = new Foe
            {
                species = Pick(), rank = (int)r, level = Math.Max(1, s.level + s.Dice(5) - 2), vigour = .9f + s.Dice(21) * .01f,
                night = (sky.Night || J.festival == Festival.BloodMoon) && s.level > 1, x = x, y = y, special = 1.75f
            };
            if (s.level < 3) foe.level = s.level;
            if (J.festival == Festival.BloodMoon) foe.vigour += .14f;
            foe.health = foe.MaxHealth;
            s.foes.Add(foe);
            s.threatIn = J.festival == Festival.Invasion ? 4 : SpawnDelay;
            return foe;
        }

        // At the rift the player picks the moment, and what comes out is at least an elite.
        public Foe Lure(float x, float y)
        {
            if (!s.IsPlaying || s.HasFoes || J.Trial || J.raid != RaidPhase.None) return null;
            int roll = s.Dice(100);
            return Spawn(x, y, roll < 60 ? FoeRank.Elite : roll < 90 ? FoeRank.Chief : FoeRank.King);
        }

        // One of a raid. All of them stand four or five levels above the hero, the first one leads and is a rank stronger.
        internal Foe Summon(int place, float x, float y)
        {
            bool leads = place == 0;
            var rank = s.level < 20 ? leads ? FoeRank.Elite : FoeRank.Common :
                s.level < 40 ? leads ? FoeRank.Chief : FoeRank.Common : leads ? FoeRank.Chief : FoeRank.Elite;
            var foe = new Foe
            {
                species = Pick(), rank = (int)rank, raid = leads ? 2 : 1, level = s.level + 4 + s.Dice(2), vigour = .95f + s.Dice(11) * .01f,
                x = x, y = y, special = 1.75f + .6f * place
            };
            foe.health = foe.MaxHealth;
            s.foes.Add(foe);
            return foe;
        }

        // Fire spirits like summer, bats like the dark: the calendar changes who shows up.
        int Pick()
        {
            int total = 0;
            for (int i = 0; i < Breed.All.Length; i++) total += Weight(i);
            int roll = s.Dice(total);
            for (int i = 0; ; i++)
            {
                roll -= Weight(i);
                if (roll < 0) return i;
            }
        }

        int Weight(int i)
        {
            var b = Breed.All[i];
            if (s.level < b.From) return 0;
            int weight = b.Season == sky.Season ? 9 : 3;
            if (b.Night) weight = sky.Night ? weight + 6 : 1;
            if (i == 10 && sky.Weather == Weather.Storm) weight += 12;
            return weight;
        }

        public static int Damage(int attack, int defence) => Math.Max(1, (int)((float)attack * attack / (attack + 2 * defence)));

        public bool InRange(Foe foe, float x, float y)
        {
            float dx = foe.x - x, dy = foe.y - y;
            return dx * dx + dy * dy <= Range * Range;
        }

        // One stroke hits every monster in the ring around the player.
        public Outcome Strike(float x, float y)
        {
            Hits.Clear();
            if (!s.IsPlaying) return Outcome.None;
            if (s.wardCooldown > 0) return Outcome.Cooldown;
            s.wardCooldown = hero.StrikeDelay;
            for (int i = s.foes.Count - 1; i >= 0; i--)
            {
                var foe = s.foes[i];
                if (!InRange(foe, x, y)) continue;
                bool critical = s.Chance(hero.Critical);
                Wound(i, (int)(hero.Attack * (critical ? 1.8f : 1) * (.92f + s.Dice(17) * .01f)), critical);
            }
            return Hits.Count > 0 ? Outcome.Hit : Outcome.Ward;
        }

        public void Lightning()
        {
            Hits.Clear();
            if (s.foes.Count == 0) return;
            int i = s.Dice(s.foes.Count);
            Wound(i, Math.Max(1, s.foes[i].MaxHealth / 4), true);
        }

        // The same reward path is used for a sword, a formation, guardians, weather and spells.
        public void Volley(float power)
        {
            Hits.Clear();
            if (!s.IsPlaying) return;
            for (int i = s.foes.Count - 1; i >= 0; i--) Wound(i, Math.Max(1, (int)(hero.Attack * power)), true);
        }

        public bool Discharge()
        {
            Hits.Clear();
            if (!s.IsPlaying || J.arrayWait > 0 || !s.HasFoes) return false;
            float force = Arrays.Strength(s);
            for (int i = s.foes.Count - 1; i >= 0; i--)
            {
                Foe foe = s.foes[i];
                float power = 0;
                for (int line = 0; line < 6 + s.expansions; line++)
                {
                    int kind = Arrays.Pattern(s, line);
                    if (kind == (int)Formation.Thunder) power += 1.6f;
                    if (kind != (int)Formation.Fire) continue;
                    int mid = Arrays.At(line, 1);
                    float dx = foe.x - Arrays.X(mid), dy = foe.y - Arrays.Y(mid);
                    if (dx * dx + dy * dy <= 25) power += 3;
                }
                if (power > 0) Wound(i, (int)(hero.Attack * Math.Min(5, power) * force), true);
            }
            if (Hits.Count == 0) return false;
            J.arrayPower = .85f;
            J.arrayWait = J.Skill(PathKind.Array, 1) ? 6 : 12;
            return true;
        }

        public bool Assist()
        {
            Hits.Clear();
            if (!s.IsPlaying || !s.HasFoes || J.assistWait > 0) return false;
            float nearest = 64, power = 0;
            int target = -1;
            bool tiger = J.With(Spirit.Tiger), fire = J.With(Spirit.Phoenix);
            if (tiger) power += .56f + .09f * Companions.Level(s, Spirit.Tiger);
            if (J.blades > 0) power += 1.15f;
            if (J.path == PathKind.Beast && J.techniqueTime > 0) power += 1.2f;
            if (power <= 0 && !fire) return false;
            for (int i = 0; i < s.foes.Count; i++)
            {
                float dx = s.foes[i].x - s.playerX, dy = s.foes[i].y - s.playerY, d = dx * dx + dy * dy;
                if (d < nearest) { nearest = d; target = i; }
            }
            if (target < 0) return false;
            Foe anchor = s.foes[target];
            for (int i = s.foes.Count - 1; i >= 0; i--)
            {
                var foe = s.foes[i];
                float dx = anchor.x - foe.x, dy = anchor.y - foe.y;
                float hit = i == target ? power : 0;
                if (fire && dx * dx + dy * dy <= 9) hit += .38f + .07f * Companions.Level(s, Spirit.Phoenix);
                if (hit > 0) Wound(i, (int)(hero.Attack * hit), false);
            }
            J.assistWait = J.blades > 0 || (J.path == PathKind.Beast && J.techniqueTime > 0) ? .85f : 2.7f;
            return true;
        }

        void Wound(int index, int damage, bool critical)
        {
            var foe = s.foes[index];
            foe.health = Math.Max(0, foe.health - damage);
            var hit = new Hit { foe = foe, damage = damage, critical = critical, seed = -1, foxSeed = -1, killed = foe.health == 0 };
            if (hit.killed)
            {
                s.foes.RemoveAt(index);
                s.repelled++;
                hit.cores = 1 + foe.rank / 2 + (J.festival == Festival.BloodMoon ? 1 : 0);
                hit.ore = foe.boss > 0 ? 8 : foe.rank >= 2 ? foe.rank : s.Chance(.22f) ? 1 : 0;
                J.cores += hit.cores;
                J.ore += hit.ore;
                if (foe.boss > 0)
                {
                    J.bossKills++;
                    J.bosses |= 1 << (foe.boss - 1);
                    J.seasonChallenge = CurrentSeason - ((CurrentSeason % 4 - (foe.boss - 1) + 4) % 4);
                    J.incense++;
                    Ascension.Grant(s);
                }
                Lineage.StrikePlant(s, Lineage.DemonMark, foe.x, foe.y, 3.6f);
                Companions.Loot(s, foe, ref hit);
                s.stones = Math.Min(FarmState.MaxStones, s.stones + foe.Stones);
                s.AddScore(foe.Points);
                if (s.Chance(.10f + .08f * foe.rank))
                {
                    int open = Math.Min(Herbs.Classic, Herbs.Starters + s.level - 1);
                    hit.seed = open - 1 - s.Dice(Math.Min(open, 12));
                    s.seeds[hit.seed]++;
                }
                if (s.Chance(.05f + .06f * foe.rank)) { hit.pill = true; s.pills++; }
                s.threatIn = Math.Max(s.threatIn, 6);
                Raid.Fallen(s, foe, ref hit);
                Phenomena.Defeat(s);
                hit.experience = hero.Gain(foe.Experience + (foe.boss > 0 ? Cultivator.Need(s.level) / 2 : 0), sky.ExperienceFactor);
            }
            Hits.Add(hit);
        }

        // Returns the damage taken, 0 for a dodge and -1 when nothing happened.
        public static float Protected(FarmState state)
        {
            var j = state.journey;
            return (1 - Arrays.Shield(state)) * (j.petGuard > 0 ? .68f : 1) * (j.spectral > 0 ? .72f : 1) *
                (j.fusion > 0 ? .65f : 1) * (1 - .04f * j.Gear(Relic.Mirror)) * (1 - .06f * j.Workers(Job.Guard));
        }

        public int Touch(Foe foe, float scale = 1, float slow = 0)
        {
            if (!s.IsPlaying || s.grace > 0 || !s.foes.Contains(foe)) return -1;
            s.grace = Grace;
            if (s.Chance(hero.Dodge)) return 0;
            int damage = Math.Max(1, (int)(Damage(foe.Attack, hero.Defence) * scale * Protected(s)));
            J.snare = Math.Max(J.snare, slow);
            s.health = Math.Max(0, s.health - damage);
            if (s.health == 0)
            {
                J.slayer = s.foes.IndexOf(foe);
                J.leisure = s.result == SeasonResult.FreePlay;
                s.result = SeasonResult.Lost;
            }
            return damage;
        }
    }
}
