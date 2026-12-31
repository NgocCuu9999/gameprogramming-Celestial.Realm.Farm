using System;

namespace CelestialFarm
{
    public enum Weather { Clear, Cloudy, Rain, Storm, Mist, Heat, Gale, Snow }

    // Garden time: a day lasts three minutes, a season two days, a year eight days.
    public sealed class Almanac
    {
        public const int DaySeconds = 180, SeasonDays = 2, YearDays = SeasonDays * 4;
        const float DayShare = .6f;
        static readonly string[] Names = { "Quang đãng", "Nhiều mây", "Mưa", "Giông", "Sương linh", "Nắng gắt", "Gió lớn", "Tuyết" };
        static readonly string[] Effects =
        {
            "Trời đẹp, cây lớn bình thường", "Mát mẻ, cây lớn bình thường", "Tự tưới mọi luống, cây lớn nhanh 15%",
            "Tự tưới mọi luống, cây lớn nhanh 10%, sét đánh yêu quái", "Linh khí dày, tu vi nhận được tăng 20%", "Cây lớn chậm 10%",
            "Kỹ năng hồi nhanh gấp rưỡi", "Cây lớn chậm 20%, riêng cây mùa đông vẫn bình thường"
        };
        // Chance of each weather in spring, summer, autumn, winter.
        static readonly int[][] Odds =
        {
            new[] { 30, 18, 26, 6, 14, 0, 6, 0 }, new[] { 30, 12, 14, 14, 4, 22, 4, 0 },
            new[] { 30, 20, 12, 4, 14, 0, 20, 0 }, new[] { 22, 20, 0, 0, 12, 0, 10, 36 }
        };
        readonly FarmState s;

        public Almanac(FarmState state) => s = state;

        public int Day => (int)(s.clock / DaySeconds);
        public int Year => Day / YearDays + 1;
        public int DayOfSeason => Day % SeasonDays + 1;
        public Season Season => (Season)(Day / SeasonDays % 4);
        public Weather Weather => (Weather)s.weather;
        public float Phase => (float)(s.clock % DaySeconds / DaySeconds);
        public bool Night => Phase >= DayShare;
        public bool Raining => Weather == Weather.Rain || Weather == Weather.Storm;

        // 0 at midnight, 1 in full daylight. Dawn and dusk take about ten seconds each.
        public float Daylight
        {
            get
            {
                float p = Phase;
                if (p < .03f) return .5f + p / .06f;
                if (p < DayShare - .06f) return 1;
                if (p < DayShare + .03f) return 1 - (p - DayShare + .06f) / .09f;
                return p < .94f ? 0 : (p - .94f) / .12f;
            }
        }

        // The day share is stretched from 5:00 to 19:00, so the clock matches the light.
        public string Clock
        {
            get
            {
                float p = Phase;
                float hour = p < DayShare ? 5 + p / DayShare * 14 : 19 + (p - DayShare) / (1 - DayShare) * 10;
                int minutes = (int)(hour * 6) * 10 % 1440;
                return (minutes / 60).ToString("00") + ":" + (minutes % 60).ToString("00");
            }
        }

        public static string Name(Weather w) => Names[(int)w];
        public static string Effect(Weather w) => Effects[(int)w];
        public float ExperienceFactor => Weather == Weather.Mist ? 1.2f : 1;
        public float CooldownFactor => Weather == Weather.Gale ? 1.5f : 1;

        public void Tick(float seconds)
        {
            s.clock += seconds;
            s.weatherLeft -= seconds;
            if (s.weatherLeft <= 0) Change();
        }

        public void Change()
        {
            var odds = Odds[(int)Season];
            int roll = s.Dice(100), next = 0;
            while (roll >= odds[next]) roll -= odds[next++];
            // The same sky twice in a row would look like nothing happened.
            if (next == s.weather) next = (int)(next == (int)Weather.Clear ? Weather.Cloudy : Weather.Clear);
            s.weather = next;
            s.weatherLeft = 50 + s.Dice(61);
        }

        // How fast this herb grows right now. 1 is the time printed in the book.
        public float Growth(Herb herb)
        {
            float rate = herb.Season == Season.Any ? 1.1f : herb.Season == Season ? 1.25f :
                (int)herb.Season == ((int)Season + 2) % 4 ? .8f : 1;
            if (herb.Night) rate *= Night ? 1.25f : .9f;
            switch (Weather)
            {
                case Weather.Rain: rate *= 1.15f; break;
                case Weather.Storm: rate *= 1.1f; break;
                case Weather.Heat: rate *= .9f; break;
                case Weather.Snow: if (herb.Season != Season.Winter) rate *= .8f; break;
            }
            return rate;
        }

        // Seconds until the next change between day and night, used by meditation.
        public float UntilTurn
        {
            get
            {
                float p = Phase;
                return ((p < DayShare ? DayShare : 1) - p) * DaySeconds + .05f;
            }
        }
    }
}
