using System;

namespace CelestialFarm
{
    public enum SeasonResult { Growing, Won, Lost, FreePlay }
    public enum Stage { Empty, Dry, Growing, Ripe }

    [Serializable]
    public sealed class Plot
    {
        public int kind = -1;
        public bool watered;
        public float elapsed;
        public float Progress => kind < 0 ? 0 : Math.Min(1f, elapsed / Herbs.All[kind].Seconds);
        public Stage Stage => kind < 0 ? Stage.Empty : !watered ? Stage.Dry :
            Progress >= 1 ? Stage.Ripe : Stage.Growing;

        public void Plant(int seed, bool wet = false, float age = 0)
        {
            kind = seed;
            watered = wet;
            elapsed = age;
        }
    }

    // Only data crosses the JSON boundary. Unity object references stay in scene components.
    [Serializable]
    public sealed class FarmState
    {
        public const int Version = 1, Rows = 3, Columns = 5, MaxHealth = 5, TargetSales = 12;
        public const int FirstLevel = 30, SecondLevel = 100;
        public int version = Version;
        public int[] seeds = { 6, 3, 2 }, stock = new int[Herbs.Count], sold = new int[Herbs.Count];
        public Plot[] plots = new Plot[Columns * Rows];
        public int stones = 36, selected, pills = 1, score, best, exp, expansions, health = MaxHealth;
        public int harvests, repelled, season = 1;
        public SeasonResult result;
        public float windCooldown, rainCooldown, wardCooldown, grace;
        public float played, threatIn = 28, spiritX, spiritY;
        public bool hasSpirit;
        public float playerX, playerY = -2.67f;
        public long savedUtc;

        public static int Index(int column, int row) => row * Columns + column;
        public int Level => exp >= SecondLevel ? 3 : exp >= FirstLevel ? 2 : 1;
        public string Realm => Level == 1 ? "Luyện Khí" : Level == 2 ? "Trúc Cơ" : "Kim Đan";
        public int NextLevel => Level == 1 ? FirstLevel : SecondLevel;
        public int TotalSold => sold[0] + sold[1] + sold[2];
        public int Varieties => (sold[0] > 0 ? 1 : 0) + (sold[1] > 0 ? 1 : 0) + (sold[2] > 0 ? 1 : 0);
        public int StockCount => stock[0] + stock[1] + stock[2];
        public int StockPrice => stock[0] * Herbs.All[0].Price + stock[1] * Herbs.All[1].Price + stock[2] * Herbs.All[2].Price;
        public int ExpansionPrice => expansions == 0 ? 60 : 90;
        public bool IsPlaying => result == SeasonResult.Growing || result == SeasonResult.FreePlay;
        public bool GoalMet => TotalSold >= TargetSales && Varieties == Herbs.Count && expansions >= 1;

        public bool Unlocked(int index)
        {
            if (index < 0 || index >= plots.Length) return false;
            int column = index % Columns;
            return column == 0 ? expansions >= 1 : column != 4 || expansions == 2;
        }

        public static FarmState NewGame(FarmState previous = null)
        {
            var data = new FarmState();
            if (previous != null)
            {
                data.season = previous.season + 1;
                data.best = Math.Max(previous.best, previous.score);
            }
            for (int i = 0; i < data.plots.Length; i++) data.plots[i] = new Plot();
            data.plots[Index(2, 2)].Plant(0, true, Herbs.All[0].Seconds);
            data.plots[Index(1, 1)].Plant(2);
            data.plots[Index(3, 1)].Plant(1, true, 7);
            return data;
        }

        static bool CountsValid(int[] values)
        {
            return values != null && values.Length == Herbs.Count &&
                Array.TrueForAll(values, v => v >= 0 && v <= 10000000);
        }

        static bool InRange(float n, float min, float max) => n >= min && n <= max;

        public bool Valid()
        {
            if (version != Version || !CountsValid(seeds) || !CountsValid(stock) || !CountsValid(sold) ||
                plots == null || plots.Length != Rows * Columns || !Herbs.Exists(selected) ||
                expansions < 0 || expansions > 2 || health < 0 || health > MaxHealth ||
                !Enum.IsDefined(typeof(SeasonResult), result) || (health == 0) != (result == SeasonResult.Lost) ||
                stones < 0 || pills < 0 || exp < 0 || score < 0 || best < 0 || harvests < 0 ||
                season < 1 || repelled < 0 || savedUtc < 0 ||
                !InRange(playerX, -8, 8) || !InRange(playerY, -4.5f, 4.5f) ||
                !InRange(spiritX, -10, 10) || !InRange(spiritY, -6, 6) ||
                !InRange(played, 0, float.MaxValue) || !InRange(threatIn, 0, 60) ||
                !InRange(windCooldown, 0, Farm.WindDelay) || !InRange(rainCooldown, 0, Farm.RainDelay) ||
                !InRange(wardCooldown, 0, Farm.WardDelay) || !InRange(grace, 0, 5)) return false;

            for (int i = 0; i < plots.Length; i++)
            {
                var plot = plots[i];
                if (plot == null || plot.kind < -1 || plot.kind >= Herbs.Count) return false;
                if (plot.kind < 0)
                {
                    if (plot.watered || plot.elapsed != 0) return false;
                }
                else if (!Unlocked(i) || !InRange(plot.elapsed, 0, Herbs.All[plot.kind].Seconds) ||
                         (!plot.watered && plot.elapsed != 0)) return false;
            }
            return true;
        }
    }
}
