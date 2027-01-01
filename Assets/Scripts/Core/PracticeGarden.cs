using System;

namespace CelestialFarm
{
    // These gardens never have an account or a save path. They use the same rules and scenes as a normal session.
    public static class PracticeGarden
    {
        public static FarmState Create(int level)
        {
            if (level != 20 && level != 61 && level != 201) throw new ArgumentOutOfRangeException(nameof(level));
            var s = FarmState.NewGame(null, 6831);
            var j = s.journey;
            s.result = SeasonResult.FreePlay;
            s.level = level;
            s.exp = level == 20 ? Cultivator.Need(20) : 0;
            s.traitPoints = (level - 1) * Cultivator.PointsPerLevel;
            var f = new Farm(s);
            foreach (int k in new[] { 1, 0, 2, 3, 4, 5 })
                f.Hero.Raise((Trait)k, Math.Min(100, (level - 1) / 2));
            s.health = f.Hero.MaxHealth;
            s.expansions = Beds.Expansions;
            s.stones = 35000;
            s.pills = 12;
            s.harvests = 150;
            s.repelled = 40;
            s.threatIn = 55;
            s.clock = 35;
            s.weatherLeft = 100;
            Ascension.Grant(s, 4);
            j.crystals = 20;
            j.raidIn = 120;
            j.changes = 6;
            j.cores = 56;
            j.ore = 85;
            j.incense = 8;
            j.nectar = 50;
            j.chapter = level == 20 ? 6 : level < 201 ? 7 : 10;
            j.bond[0] = level == 201 ? 160 : 75;
            j.tame = level == 20 ? 5 : 63;
            if (level >= 61)
            {
                j.bond[2] = 120;
                j.party = 1 << (int)Spirit.Tiger;
                for (int i = 0; i < (level > 61 ? 12 : 3); i++) Lineage.Discover(s, Herbs.Secret + i);
            }
            foreach (int k in new[] { 0, 1, 2, 3, 4, 5, 7, 10, 11, 12, 16, 17, 20, 203, 204, 207, 211 })
            {
                s.seeds[k] = 12;
                s.stock[k] = 12;
                s.grown[k] = 20;
            }
            int[] kinds = {
                203, 207, 211, 1, 2, 1, 3, 205, 5,
                0, 1, 0, 2, 0, 2, 2, 1, 2, 0, 2, 0, 1, 0, 1, 10, 16, 20, 9, 17, 11
            };
            for (int i = 0; i < kinds.Length; i++)
            {
                int kind = kinds[i];
                double progress = i < 6 ? .88 : i % 3 == 1 ? 1 : .55;
                s.plots[i].Plant(kind, true, Herbs.All[kind].Seconds * progress);
            }
            s.plots[8].Plant(-1);
            s.plots[27].Plant(-1);
            f.Field.Lineage.Observe();
            for (int i = 0; i < Arrays.Lines; i++)
                if (Arrays.Pattern(s, i) >= 0) Arrays.Protect(s, i);
            return s;
        }
    }
}
