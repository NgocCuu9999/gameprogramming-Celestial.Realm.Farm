namespace CelestialFarm
{
    public sealed class Herb
    {
        public readonly string Name, ShortName;
        public readonly int Cost, Price, Seconds, Experience, Points;
        public int SeedResale => Cost / 2;

        public Herb(string name, string shortName, int cost, int price, int seconds, int experience, int points)
        {
            Name = name;
            ShortName = shortName;
            Cost = cost;
            Price = price;
            Seconds = seconds;
            Experience = experience;
            Points = points;
        }
    }

    public static class Herbs
    {
        public const int Count = 3;
        public static readonly Herb[] All =
        {
            new Herb("Bạch Linh Thảo", "Bạch Thảo", 4, 10, 12, 10, 15),
            new Herb("Hỏa Linh Chi", "Linh Chi", 8, 21, 20, 15, 30),
            new Herb("Bích Tâm Liên", "Bích Liên", 12, 34, 30, 20, 50)
        };

        public static bool Exists(int kind) => kind >= 0 && kind < Count;
    }
}
