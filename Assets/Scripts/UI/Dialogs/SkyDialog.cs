using System;
using UnityEngine;

namespace CelestialFarm
{
    // Season, hour and weather, and what each of them does to the garden.
    public sealed class SkyDialog : Dialog
    {
        static readonly string[] SeasonNotes =
        {
            "Mưa nhiều, đỡ công tưới", "Hay nắng gắt và giông", "Gió lớn, kỹ năng hồi nhanh", "Tuyết rơi, cây lớn chậm"
        };

        public SkyDialog(GardenController game) : base(game) { }

        protected override void Build(string notice)
        {
            var card = Open("Almanac", "Thiên thời", 1120, 780);
            var sky = Farm.Sky;
            Ui.Box(card, 40, 108, 1040, 92, Ui.Dark);
            Ui.IconImage(card, Art.Symbol(sky.Night ? Glyph.Moon : Glyph.Sun), 58, 116, 76);
            Ui.Label(card, "Năm " + sky.Year + ", mùa " + Herbs.Name(sky.Season) + ", ngày " + sky.DayOfSeason + "/" + Almanac.SeasonDays, 150, 116, 420, 40, 23, Ui.LightGold, true);
            Ui.Label(card, sky.Clock + "  ·  " + (sky.Night ? "Ban đêm, yêu quái mạnh hơn" : "Ban ngày") + "  ·  " + (sky.Night ? "Sáng" : "Tối") + " sau " +
                Herbs.Time(sky.UntilTurn), 150, 154, 440, 34, 17, Ui.Cream);
            Ui.IconImage(card, Art.Symbol((Glyph)(int)sky.Weather), 606, 116, 76);
            Ui.Label(card, Almanac.Name(sky.Weather), 698, 116, 370, 40, 23, Ui.LightGold, true);
            Ui.Fit(Ui.Label(card, Almanac.Effect(sky.Weather), 698, 154, 370, 38, 17, Ui.Cream), 12);
            for (int i = 0; i < 4; i++)
            {
                bool now = i == (int)sky.Season;
                float x = 40 + 263 * i;
                Ui.Box(card, x, 214, 251, 168, now ? Ui.LightGold : Ui.Paper);
                Ui.IconImage(card, Art.Symbol(Glyph.Spring + i), x + 12, 222, 64);
                Ui.Label(card, "Mùa " + Herbs.Name((Season)i), x + 88, 228, 156, 50, 22, Ui.Dark, true);
                Ui.Label(card, "Cây mùa " + Herbs.Name((Season)i) + " nhanh 25%\nCây mùa " + Herbs.Name((Season)((i + 2) % 4)) + " chậm 20%\n" + SeasonNotes[i],
                    x + 14, 290, 230, 84, 16, Ui.Ink);
            }
            foreach (Weather weather in Enum.GetValues(typeof(Weather)))
            {
                int i = (int)weather;
                float x = 40 + 526 * (i % 2), y = 396 + 72 * (i / 2);
                Ui.Box(card, x, y, 514, 65, weather == sky.Weather ? Ui.LightGold : Ui.Paper, true);
                Ui.IconImage(card, Art.Symbol((Glyph)i), x + 9, y + 6, 53);
                Ui.Label(card, Almanac.Name(weather), x + 74, y + 4, 430, 29, 18, Ui.Dark, true);
                Ui.Fit(Ui.Label(card, Almanac.Effect(weather), x + 74, y + 32, 432, 28, 15, Ui.Stone), 11);
            }
            Ui.Notice(card, notice.Length > 0 ? notice : "Một ngày dài 3 phút, mỗi mùa " + Almanac.SeasonDays + " ngày. Đến Đình Tọa Thiền để chờ sáng hoặc tối.",
                40, 694, 820, 60, 18);
            Ui.Button(card, "Return", "Về vườn", 872, 700, 208, 50, Close);
        }
    }
}
