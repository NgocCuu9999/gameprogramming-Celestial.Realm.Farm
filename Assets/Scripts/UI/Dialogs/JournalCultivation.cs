using UnityEngine;

namespace CelestialFarm
{
    public sealed partial class JournalDialog
    {
        PathKind selectedPath = PathKind.Sword;
        Rite power;
        Weather weather = Weather.Rain;
        public void Pick(Rite rite) => power = rite;

        void Realm()
        {
            var a = Farm.Ascension;
            bool peak = Farm.Hero.AtPeak;
            bool complete = Cultivator.Complete(S.level);
            int gate = Ascension.Gate(S.level);
            Paper(0, 0, 990, 162, true);
            Picture(peak ? Art.Symbol(Glyph.Crown) : GatePill(S.level), 22, 23, 108);
            Line(Cultivator.Title(S.level) + "   ·   Cấp " + S.level, 148, peak ? 11 : 4, 546, 42, 25, true, Ui.LightGold);
            if (!peak) Layers(complete);
            string tried = Ui.Number(S.exp) + " / " + Ui.Number(Cultivator.Need(S.level));
            string next = peak ? "Đã lên tới đỉnh. Mở Tông môn để nhận đệ tử." : Farm.Hero.Waiting ?
                "Đầy tu vi   ·   Dự trữ " + Ui.Number(J.gateReserve) + "   ·   " + a.Waves + " đợt lôi kiếp" :
                "Tu vi " + tried + "   ·   " + (complete ? "Tích đầy để độ kiếp vào " + Cultivator.Realm(S.level + 1) : "Viên mãn ở cấp " + (gate + 1) * Cultivator.RealmLevels);
            Line(next, 148, peak ? 57 : 78, 548, peak ? 42 : 34, 18, false, Ui.Cream);
            Line(peak ? "Bạn có thể tiếp tục chơi tự do." : "Có " + a.Pills + " " + Alchemy.GatePill(S.level) +
                (S.HasFoes ? "   ·   Hãy trấn hết yêu quái." : J.raid != RaidPhase.None ? "   ·   Đại yêu sắp tới." : "   ·   Mỗi lần thử tốn một viên."), 148, peak ? 101 : 114, 548, peak ? 40 : 36, 18, true, Ui.Mint);
            if (peak) Act("Go sect", "Tông môn", 715, 54, 246, () => Go(JourneyTab.Sect), true, true);
            else
            {
                Act("Begin trial", "Bắt đầu độ kiếp", 715, 23, 246, () => {
                    string text = a.Start();
                    // A live trial immediately shows its own countdown and instructions.
                    Say(J.Trial ? null : text, J.Trial);
                }, a.Ready, true);
                Act("Make gate pill", "Luyện đan", 715, 88, 118, () => { recipe = Formula.Ascent; Go(JourneyTab.Alchemy); });
                Act("Buy gate pill", "Mua đan", 843, 88, 118, Game.ShowMedicine);
            }

            for (int i = 0; i < 10; i++)
            {
                int k = i;
                int level = Ascension.Required((Rite)i);
                int x = (i % 2) * 223, y = 179 + (i / 2) * 88;
                bool picked = (int)power == i, open = S.level >= level;
                var tile = Ui.Image(body, "Power " + i, Art.Panel, x, y, 211, 78, picked ? Ui.Teal : Ui.Paper);
                Ui.Bind(tile, () => { power = (Rite)k; Redraw(); });
                Line(Ascension.Gifts[i], x + 8, y + 5, 195, 36, 19, true, picked ? Ui.Cream : Ui.Ink, true);
                Line(open ? Cultivator.Realm(level) + (i < QuickBar.Signs.Length ? "  ·  Phím " + QuickBar.Signs[i] : "") : "Cấp " + level + " · " + Cultivator.Realm(level),
                    x + 8, y + 43, 195, 25, 15, true, picked ? Ui.LightGold : Ui.Stone, true);
            }
            Paper(454, 179, 536, 430);
            int p = (int)power;
            Head(Ascension.Gifts[p], 482, 202, 470);
            Line(Ascension.Notes[p], 482, 252, 474, 80, 20);
            bool unlocked = S.level >= Ascension.Required(power);
            float wait = a.Wait(power);
            string status = unlocked ? wait > 0 ? "Hồi sau " + Herbs.Time(wait) : "Đã lĩnh ngộ" : "Mở khi đạt cấp " + Ascension.Required(power);
            if (power == Rite.Sky)
            {
                Act("Sky prev", "<", 485, 346, 63, () => { weather = (Weather)(((int)weather + 7) % 8); Redraw(); });
                Act("Sky next", ">", 895, 346, 63, () => { weather = (Weather)(((int)weather + 1) % 8); Redraw(); });
                Picture(Art.Symbol((Glyph)weather), 565, 341, 57);
                Line(Almanac.Name(weather), 634, 343, 248, 54, 20, true);
            }
            else if (power == Rite.Revive && J.lastSeed >= 0)
            {
                Picture(Art.Crop(J.lastSeed), 481, 343, 90);
                Line(Herbs.All[J.lastSeed].Name, 587, 339, 367, 41, 19, true);
                Line(S.plots[J.lastPlot].kind < 0 ? "Giữ lại tiến độ cũ" : "Ô cũ đã có cây, hoàn 1 hạt", 587, 385, 367, 42, 18);
            }
            else if (power == Rite.Field)
            {
                var plot = J.pocket;
                int kind = plot.kind < 0 ? S.selected : plot.kind;
                Picture(Art.Crop(kind), 481, 343, 90);
                Line(Herbs.All[kind].Name, 587, 339, 367, 41, 19, true);
                Line(plot.kind < 0 ? "Đang cầm " + S.seeds[kind] + " hạt" : plot.Stage == Stage.Ripe ? "Đã chín" :
                    "Còn " + Herbs.Time(Farm.Field.Remaining(plot) * .5), 587, 385, 367, 42, 18);
            }
            else
            {
                Picture(Art.Gift(power), 483, 333, 100);
                Line(Cultivator.Realm(Ascension.Required(power)), 598, 345, 345, 70, 25, true, Ui.Teal);
            }
            Line(status, 482, 452, 476, 40, 19, true, unlocked ? Ui.Teal : Ui.Stone);
            string action = power == Rite.Sect ? "Đến tông môn" : power == Rite.Field ? J.pocket.kind < 0 ? "Gieo hạt đang cầm" : "Thu linh điền" :
                power == Rite.Flight && J.mounted ? "Thu kiếm" : "Thi triển";
            Act("Cast power", action, 481, 519, 478, () => {
                if (power == Rite.Sect) Go(JourneyTab.Sect);
                else Game.CastGift(power, weather);
            }, unlocked && wait <= 0 && (power != Rite.Revive || J.lastSeed >= 0) && (power != Rite.Field || J.pocket.kind < 0 || J.pocket.Stage == Stage.Ripe), true, 60);
        }

        // Nine layers and the completion in front of the gate. Everything that is behind the hero is filled.
        void Layers(bool complete)
        {
            int layer = Cultivator.Layer(S.level);
            for (int i = 1; i <= Cultivator.Layers + 1; i++)
            {
                bool last = i > Cultivator.Layers, now = last ? complete : !complete && i == layer, done = !last && (complete || i < layer);
                float x = 148 + 50 * (i - 1), wide = last ? 92 : 44;
                Ui.Box(body, x, 48, wide, 26, now ? Ui.LightGold : done ? Ui.Mint : Ui.Teal, true);
                Line(last ? "Viên mãn" : i.ToString(), x, 47, wide, 26, 15, true, now || done ? Ui.Deep : Ui.Pale, true);
            }
        }

        void Paths()
        {
            var a = Farm.Ascension;
            for (int i = 0; i < 5; i++)
            {
                var path = (PathKind)(i + 1);
                Choose("Path " + i, Ascension.Paths[i+1], i * 200, 0, 190, selectedPath == path, () => { selectedPath = path; Redraw(); }, 60);
            }
            Paper(0, 78, 990, 108, true);
            int p = (int)selectedPath - 1;
            bool here = J.path == selectedPath;
            bool change = J.path != PathKind.None && !here;
            Line("Hiện tại   ·   " + Ascension.Paths[(int)J.path], 25, 89, 642, 42, 22, true, Ui.LightGold);
            Line(S.Peak < 21 ? "Cần độ kiếp vào Trúc Cơ để nhập đạo." : "Còn " + a.SkillPoints + " điểm   ·   " + J.changes + " Chuyển Đạo Đan" +
                (change ? "   ·   Đổi đạo hoàn điểm cũ." : ""), 25, 133, 642, 35, 18, false, Ui.Cream);
            Act("Choose path", here ? "Đang tu" : change ? "Đổi đạo   ·   1 đan" : "Nhập đạo miễn phí",
                691, 105, 272, () => Say(a.Follow(selectedPath)), !here && S.Peak >= 21 && (!change || J.changes > 0), true);
            // Vertical stem, two branches, one capstone.
            Ui.Box(body, 491, 268, 8, 252, Ui.Line, true);
            Ui.Box(body, 227, 312, 536, 6, Ui.Line, true);
            Ui.Box(body, 227, 482, 536, 6, Ui.Line, true);
            foreach (int column in new[] { 225, 759 }) Ui.Box(body, column, 312, 6, 176, Ui.Line, true);
            for (int i = 0; i < 4; i++)
            {
                int node = i, x = i == 1 ? 0 : i == 2 ? 517 : 258, y = i == 0 ? 201 : i == 3 ? 505 : 341;
                bool done = J.Skill(selectedPath, i);
                Paper(x, y, 473, 104, done);
                Line(Ascension.Skills[p,i], x+18, y+10, 307, 35, 21, true, done ? Ui.LightGold : Ui.Teal);
                Line(Ascension.Details[p,i], x+18, y+48, 306, 47, 17, false, done ? Ui.Cream : Ui.Ink);
                if (done && i == 3)
                    Act("Technique", J.techniqueWait > 0 ? Herbs.Time(J.techniqueWait) : "Dùng  K", x+331, y+26, 125, () => Say(a.Technique(), true), J.techniqueWait <= 0, true);
                else
                    Act("Learn " + i, done ? "Đã học" : "Học", x+331, y+26, 125, () => Say(a.Learn(node)), !done && here && a.CanLearn(i), done);
            }
        }

        void Sect()
        {
            Paper(0, 0, 990, 140, true);
            Picture(Art.Symbol(Glyph.Crown), 19, 14, 106);
            Line("Linh Dược Tông", 153, 13, 523, 53, 30, true, Ui.LightGold);
            Line(J.founded ? "Đợt làm việc tiếp theo sau " + Herbs.Time(J.chores) : "Đạt Tiên Đế để dựng tông môn.", 153, 72, 524, 43, 19, false, Ui.Cream);
            Act("Found sect", J.founded ? "Đã khai tông" : "Khai tông", 715, 46, 241, () => Say(Farm.Chronicle.Found()), !J.founded && S.level >= 201, true);
            for (int n = 0; n < 3; n++)
            {
                int index = n, y = 156 + n * 109;
                Paper(0, y, 990, 98);
                Picture(Art.SpiritArt(32+n), 16, y+2, 91);
                Line(Chronicle.Disciples[n], 120, y + 5, 186, 84, 23, true, Ui.Teal);
                if ((J.students & (1 << n)) == 0)
                {
                    Line(new[] { "Muốn học cách chăm linh dược.", "Đã quen trông lò từ nhỏ.", "Mong được giữ yên sơn môn." }[n],
                        296, y + 9, 416, 76, 18, false, Ui.Stone);
                    Act("Recruit " + n, "Nhận đệ tử", 719, y + 22, 241, () => Say(Farm.Chronicle.Recruit(index)), J.founded, true);
                    continue;
                }
                for (int k = 0; k < 4; k++)
                {
                    int job = k;
                    var button = Ui.Chip(body, "Duty " + n + " " + k, Chronicle.Duties[k], 295 + 171*k, y+21, 157, 55,
                        J.disciples[n] == k, () => Say(Farm.Chronicle.Assign(index, (Job)job)), 18);
                    Ui.Available(button, J.founded);
                }
            }
            Line("Gieo " + Herbs.All[J.sowKind].Name + "   ·   Còn " + S.seeds[J.sowKind] + " hạt", 14, 483, 485, 50, 19, true, Ui.Teal);
            Act("Set seed", "Dùng hạt đang cầm   ·   " + Herbs.All[S.selected].Name, 501, 483, 478, () => Say(Farm.Chronicle.SetSeed()), J.founded, false, 47);
            Line("Mỗi 30 giây, mỗi người chăm vườn gieo 1 ô, giữ hạt cuối, tưới và tăng trưởng 90 giây. Luyện đan đổi 2 Bạch Linh Thảo lấy 3 đan hồi phục. Hộ viện làm chậm quái và hồi 16% máu.",
                15, 535, 961, 76, 18);
        }
    }
}
