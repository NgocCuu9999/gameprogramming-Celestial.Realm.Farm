using System;
using System.Collections.Generic;

namespace CelestialFarm
{
    public enum RaidPhase { None, Warning, Assault, Fury }

    // Great demons: four or five at once, above the level of the hero and the only source of spirit crystals.
    // Whoever still stands when the assault ends breaks something, recovers and strikes harder from then on.
    // When the second term is over as well they walk off and have the last word.
    public sealed class Raid
    {
        public const int From = 10, CleanBonus = 3;
        public const float FirstWait = 150, Wait = 300, Early = 210, Recovered = .9f, Rage = 1.35f;
        static readonly float[] Lengths = { 0, 12, 90, 60 };
        readonly Farm f;
        FarmState S => f.State;
        Journey J => S.journey;
        // What a demon broke: the index of a plot, or -1 for the furnace.
        public event Action<Foe, int> Smashed;
        // Those who walked off unbeaten, the leader first.
        public event Action<List<Foe>> Left;

        public Raid(Farm farm) => f = farm;

        public static float Length(RaidPhase phase) => Lengths[(int)phase];
        public int Standing => S.foes.FindAll(foe => foe.raid > 0).Count;

        // The time has come. Until the garden is clear and no event is running nobody else turns up either.
        public static bool Due(FarmState s) => s.level >= From && s.harvests > 0 && s.journey.raid == RaidPhase.None &&
            s.journey.festival == Festival.None && s.journey.raidIn <= 0;

        bool Clear => S.IsPlaying && S.level >= From && S.harvests > 0 && !J.within && !S.HasFoes &&
            J.raid == RaidPhase.None && J.festival == Festival.None;

        // The hero may challenge them, but not right after the last visit.
        public float CallWait => Math.Max(0, J.raidIn - Early);
        public bool CanCall => Clear && CallWait <= 0;

        public string Call()
        {
            if (S.level < From) return "Chưa thể khiêu chiến. Đại yêu chỉ để mắt tới người từ cấp " + From + ".";
            if (CallWait > 0) return "Chưa thể khiêu chiến. Chờ thêm " + Herbs.Time(CallWait) + ".";
            if (!CanCall) return "Chưa thể khiêu chiến lúc này. Hãy trấn hết yêu quái và chờ kỳ ngộ kết thúc.";
            Begin();
            return "Đã khiêu chiến! Đại yêu sẽ tới sau " + Herbs.Time(J.raidLeft) + ".";
        }

        void Begin()
        {
            J.raid = RaidPhase.Warning;
            J.raidLeft = Length(J.raid);
            J.raids++;
        }

        public void Tick(float seconds)
        {
            if (J.within) return;
            if (J.raid == RaidPhase.None)
            {
                if (S.level < From || S.harvests == 0 || f.Battle.Quiet) return;
                J.raidIn = Math.Max(0, J.raidIn - seconds);
                if (J.raidIn <= 0 && Clear) Begin();
                return;
            }
            if (J.raid != RaidPhase.Warning && Standing == 0) { Close(S); return; }
            J.raidLeft = Math.Max(0, J.raidLeft - seconds);
            if (J.raidLeft > 0) return;
            switch (J.raid)
            {
                case RaidPhase.Warning: Arrive(); break;
                case RaidPhase.Assault: Ravage(); break;
                default: Leave(); break;
            }
        }

        // They come from every side, but nobody steps out of the ground right beside the hero.
        void Arrive()
        {
            int doors = Battle.Doors.GetLength(0), far = 0, count = 4 + S.Dice(2);
            for (int i = 1; i < doors; i++) if (Away(i) > Away(far)) far = i;
            for (int i = 0; i < count; i++)
            {
                int door = Away(i % doors) < 16 ? far : i % doors;
                f.Battle.Summon(i, Battle.Doors[door, 0] + .45f * (i - 2), Battle.Doors[door, 1] + .5f * (i % 2));
            }
            J.raid = RaidPhase.Assault;
            J.raidLeft = Length(J.raid);
        }

        float Away(int door)
        {
            float dx = Battle.Doors[door, 0] - S.playerX, dy = Battle.Doors[door, 1] - S.playerY;
            return dx * dx + dy * dy;
        }

        // The leader goes for the furnace, each of the others for the plot next to it. Hộ Sơn saves one of them,
        // and half of the open plots always stay whole, so that the harvest can pay for the repairs.
        void Ravage()
        {
            var left = S.foes.FindAll(foe => foe.raid > 0);
            int room = S.OpenPlots / 2 - Ruined(S), spared = Arrays.Has(S, Formation.Shield) ? 1 : 0;
            foreach (var foe in left)
            {
                if (foe.raid == 2 && !J.furnaceDown)
                {
                    J.furnaceDown = true;
                    Smashed?.Invoke(foe, -1);
                    continue;
                }
                if (spared-- > 0 || room <= 0) continue;
                int at = Target(foe);
                if (at < 0) continue;
                room--;
                S.plots[at].Plant(-1);
                S.plots[at].broken = true;
                Smashed?.Invoke(foe, at);
            }
            Arrays.Sync(S);
            foreach (var foe in left)
            {
                foe.fury = true;
                foe.health = Math.Max(foe.health, (int)(foe.MaxHealth * Recovered));
            }
            J.raid = RaidPhase.Fury;
            J.raidLeft = Length(J.raid);
        }

        // The nearest plant. Bare soil is only worth a kick when nothing grows.
        int Target(Foe foe)
        {
            int best = -1;
            float least = float.MaxValue;
            for (int i = 0; i < S.OpenPlots; i++)
            {
                if (S.plots[i].broken) continue;
                float dx = foe.x - Arrays.X(i), dy = foe.y - Arrays.Y(i), cost = dx * dx + dy * dy + (S.plots[i].kind < 0 ? 1000 : 0);
                if (cost >= least) continue;
                least = cost;
                best = i;
            }
            return best;
        }

        void Leave()
        {
            var gone = S.foes.FindAll(foe => foe.raid > 0);
            S.foes.RemoveAll(foe => foe.raid > 0);
            Close(S);
            Left?.Invoke(gone);
        }

        internal static void Close(FarmState s)
        {
            s.journey.raid = RaidPhase.None;
            s.journey.raidLeft = 0;
            s.journey.raidIn = Wait + s.Dice(61);
            s.threatIn = Math.Max(s.threatIn, 15);
        }

        // Called for every beaten monster. The last demon ends the raid, and doing it before anything broke pays extra.
        internal static void Fallen(FarmState s, Foe foe, ref Hit hit)
        {
            if (foe.raid == 0) return;
            var j = s.journey;
            hit.crystals = Crystals(foe);
            bool clean = j.raid == RaidPhase.Assault;
            if (j.raid != RaidPhase.None && !s.foes.Exists(other => other.raid > 0))
            {
                if (clean)
                {
                    hit.bonus = CleanBonus;
                    j.raidWins++;
                    s.AddScore(300);
                }
                Close(s);
            }
            j.crystals += hit.crystals + hit.bonus;
        }

        // The stronger the rank, the more crystals: 1, 2 or 3.
        public static int Crystals(Foe foe) => foe.raid == 0 ? 0 : foe.rank;

        public static int Ruined(FarmState s)
        {
            int count = 0;
            foreach (var plot in s.plots) if (plot.broken) count++;
            return count;
        }

        public static int PlotPrice(FarmState s) => Pharmacy.Round(2 * Pharmacy.Unit(s.level));
        public static int FurnacePrice(FarmState s) => 5 * PlotPrice(s);
        public static int Bill(FarmState s) => Ruined(s) * PlotPrice(s) + (s.journey.furnaceDown ? FurnacePrice(s) : 0);

        // Rebuilding costs source stones. Index -1 is the furnace.
        public static Outcome Mend(FarmState s, int plot)
        {
            bool furnace = plot < 0;
            if (!s.IsPlaying || (furnace ? !s.journey.furnaceDown : !s.Unlocked(plot) || !s.plots[plot].broken)) return Outcome.None;
            int price = furnace ? FurnacePrice(s) : PlotPrice(s);
            if (s.stones < price) return Outcome.NoMoney;
            s.stones -= price;
            if (furnace) s.journey.furnaceDown = false;
            else s.plots[plot].broken = false;
            return Outcome.Mend;
        }

        // Plots first, because they earn the rest. Stops when the money is gone.
        public static Outcome MendAll(FarmState s)
        {
            if (!s.IsPlaying || Bill(s) == 0) return Outcome.None;
            var result = Outcome.NoMoney;
            for (int i = 0; i < s.OpenPlots; i++)
                if (Mend(s, i) == Outcome.Mend) result = Outcome.Mend;
            if (Mend(s, -1) == Outcome.Mend) result = Outcome.Mend;
            return result;
        }
    }
}
