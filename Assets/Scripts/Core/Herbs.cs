using System;

namespace CelestialFarm
{
    public enum Rank { Common, Spirit, Mystic, Earth, Heaven }
    public enum Season { Spring, Summer, Autumn, Winter, Any }

    public sealed class Herb
    {
        public readonly string Name, Note;
        public readonly int Cost, Price, Seconds, Experience, Points, Seedling;
        public readonly Rank Rank;
        public readonly Season Season;
        public readonly bool Night;
        public int SeedResale => Cost / 2;

        public Herb(string name, string note, int cost, int price, int seconds, int experience, int points,
            int rank = 0, int season = 4, int seedling = 0, bool night = false)
        {
            Name = name;
            Note = note;
            Cost = cost;
            Price = price;
            Seconds = seconds;
            Experience = experience;
            Points = points;
            Rank = (Rank)rank;
            Season = (Season)season;
            Seedling = seedling;
            Night = night;
        }
    }

    // The original indices are stable across saves. Extra seeds have independent requirements.
    public static class Herbs
    {
        public const int Starters = 3, Classic = 203, Extra = 12, Secret = Classic + Extra, Count = Secret + 12, Families = 12;
        public static readonly int[] BonusLevels = { 2, 5, 14, 28, 3, 8, 18, 35, 4, 10, 22, 45 };
        public static readonly Herb[] All = Join(new[]
        {
            new Herb("Bạch Linh Thảo", "Cỏ trắng dễ sống, bài học đầu của dược đồng", 4, 10, 60, 10, 15, 0, 0),
            new Herb("Hỏa Linh Chi", "Nấm lửa, sưởi ấm kinh mạch", 8, 21, 90, 15, 30, 0, 1, 2),
            new Herb("Bích Tâm Liên", "Sen biếc, giữ tâm trong sáng", 12, 34, 150, 20, 50, 0, 4, 7)
        }, Join(HerbTable.New, ValleyTable.New));

        static readonly string[] Ranks = { "Phàm phẩm", "Linh phẩm", "Huyền phẩm", "Địa phẩm", "Thiên phẩm" };
        static readonly string[] Seasons = { "Xuân", "Hạ", "Thu", "Đông", "Bốn mùa" };

        static Herb[] Join(Herb[] first, Herb[] rest)
        {
            var all = new Herb[first.Length + rest.Length];
            first.CopyTo(all, 0);
            rest.CopyTo(all, first.Length);
            return all;
        }

        public static bool Exists(int kind) => kind >= 0 && kind < Count;
        public static int LevelOf(int kind) => kind >= Secret ? -1 : kind >= Classic ? BonusLevels[kind - Classic] : kind < Starters ? 1 : kind - Starters + 2;
        public static int OpenedAt(int level) => level < 2 || level > Classic - Starters + 1 ? -1 : level + Starters - 2;
        public static string Name(Rank rank) => Ranks[(int)rank];
        public static string Name(Season season) => Seasons[(int)season];

        // 45s, 12p, 5g 20p, 2n 3g: short enough for a label under a plant.
        public static string Time(double seconds)
        {
            long s = (long)Math.Ceiling(Math.Max(0, seconds));
            if (s < 60) return s + "s";
            if (s < 3600) return s % 60 == 0 || s >= 600 ? s / 60 + "p" : s / 60 + "p" + (s % 60).ToString("00");
            if (s < 86400) return s / 3600 + "g" + (s % 3600 < 60 ? "" : " " + s % 3600 / 60 + "p");
            return s / 86400 + "n" + (s % 86400 < 3600 ? "" : " " + s % 86400 / 3600 + "g");
        }
    }
}
