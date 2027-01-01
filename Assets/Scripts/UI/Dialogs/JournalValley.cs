using UnityEngine;

namespace CelestialFarm
{
    public sealed partial class JournalDialog
    {
        void Pets()
        {
            var pets = Farm.Pets;
            Paper(0, 0, 990, 64, true);
            Line("Đồng hành " + Journey.Bits(J.party) + " / " + pets.Slots, 17, 0, 276, 64, 20, true, Ui.Mint);
            int food = Produce.Cheapest(S);
            string next = J.nectar > 0 ? "Mật linh" : food < 0 ? "Hết thức ăn" : Herbs.All[food].Name;
            Line("Mật linh " + J.nectar + "      ·      Bữa kế   " + next, 304, 0, 660, 64, 19, true, Ui.Cream, true);
            for (int i = 0; i < 6; i++)
            {
                var pet = (Spirit)i;
                int x = (i % 2) * 501, y = 77 + (i / 2) * 181;
                bool owned = J.Has(pet), active = J.With(pet);
                int level = Companions.Level(S, pet);
                Paper(x, y, 489, 171);
                Picture(Art.SpiritArt(level == 9 ? 12 + i : i * 2), x+7, y+7, 96);
                Line(pets.Name(pet), x+108, y+4, 224, 40, 21, true, Ui.Teal);
                Line(owned ? "Cấp " + level + "  ·  " + J.bond[i] + "/160" : "Chưa kết duyên", x+317, y+4, 157, 40, 16, true, Ui.Stone, true);
                Line(Companions.Gifts[i], x+108, y+40, 360, 62, 17);
                if (owned)
                {
                    Act("Partner " + i, active ? "Cho nghỉ" : "Đồng hành", x+16, y+109, 220, () => Say(pets.Toggle(pet)), true, active, 46);
                    Act("Feed " + i, level == 9 ? "Đã tiến hóa" : "Cho ăn", x+249, y+109, 220, () => Say(pets.Feed(pet)), level < 9 && (J.nectar > 0 || food >= 0), false, 46);
                }
                else
                {
                    bool visiting = J.festival == Festival.Visitor && J.visitor == i;
                    int cost = Companions.TameCost(pet);
                    Act("Tame " + i, visiting ? "Kết duyên miễn phí" : "Thu phục   ·   " + cost + " yêu đan", x+16, y+109, 453,
                        () => Say(visiting ? Farm.Events.Visit() : pets.Tame(pet)), visiting || J.cores >= cost, visiting, 46);
                }
            }
        }

        void Relics()
        {
            Paper(0, 0, 990, 64, true);
            Line("Đang mang " + Journey.Bits(J.equipped) + " / 3     ·     Công " + Farm.Hero.Attack + "     ·     Thủ " + Farm.Hero.Defence + "     ·     " + J.ore + " tinh quặng",
                20, 0, 950, 64, 20, true, Ui.Cream, true);
            for (int i = 0; i < 6; i++)
            {
                var relic = (Relic)i;
                int x = (i % 2) * 501, y = 77 + (i / 2) * 181;
                int level = J.forge[i], cost = Companions.ForgeCost(level);
                bool active = J.Gear(relic) > 0;
                Paper(x, y, 489, 171);
                Picture(Art.SpiritArt(18+i), x+6, y+5, 98);
                Line(Companions.Relics[i] + "   +" + level + (J.Marked(i) ? "   ·   Vân Du +1" : ""), x+114, y+11, 355, 40, 22, true, Ui.Teal);
                Line(Companions.Effects[i] + " mỗi bậc", x+114, y+51, 355, 40, 17);
                Act("Forge " + i, level==5 ? "Đạt tối đa" : (level==0 ? "Rèn" : "Nâng") + "   ·   " + cost + " quặng", x+16, y+109, 245,
                    () => Say(Farm.Pets.Forge(relic)), level < 5 && J.ore >= cost, false, 46);
                Act("Equip " + i, active ? "Tháo xuống" : "Trang bị", x+273, y+109, 198, () => Say(Farm.Pets.Equip(relic)), level > 0, active, 46);
            }
        }

        void Events()
        {
            var e = Farm.Events;
            int n = (int)J.festival;
            Sprite[] signs = { Art.Symbol(Glyph.Sky), Art.Symbol(Glyph.Moon), Art.SpiritArt(35), Art.SpiritArt(28), Art.Symbol(Glyph.Root),
                Art.SpiritArt(J.visitor * 2), Art.SpiritArt(29), Art.Symbol(Glyph.Monster) };
            Paper(0, 0, 990, 268, true);
            Picture(signs[n], 18, 14, J.festival == Festival.Contest ? 104 : 145);
            Line(e.Title, 181, 16, 534, 49, 27, true, Ui.LightGold);
            bool early = S.harvests == 0;
            Line(n > 0 ? "Còn " + Herbs.Time(J.eventLeft) : early ? "" : "Kỳ ngộ sau " + Herbs.Time(J.eventIn), 715, 17, 250, 48, 20, true, Ui.Mint, true);
            Line(early ? "Sau lần hái đầu tiên, dược cốc bắt đầu đón khách." : Phenomena.Notes[n], 181, 65, 767, J.festival == Festival.Contest ? 56 : 80, 20, false, Ui.Cream);
            switch (J.festival)
            {
                case Festival.None:
                    Line("Đã gặp " + Journey.Bits(J.eventsSeen) + " / 7 kỳ ngộ  ·  Có " + J.incense + " hương", 35, 174, 507, 58, 19, true, Ui.Cream);
                    Act("Invite", J.incense > 0 ? "Thắp 1 hương" : "Gọi sớm   ·   2 yêu đan", 568, 174, 384,
                        () => Say(e.Invite()), S.harvests > 0 && !J.Trial && (J.incense > 0 || J.cores >= 2), true, 56);
                    break;
                case Festival.Trader:
                    for (int i = 0; i < 4; i++) Offer(e, i);
                    break;
                case Festival.Visitor:
                    Act("Visit", (J.stockFlags & 1) != 0 ? "Đã gặp" : J.Has((Spirit)J.visitor) ? "Nhận 5 mật linh" :
                        "Thu phục " + Companions.Names[J.visitor], 263, 173, 462, () => Say(e.Visit()), J.stockFlags == 0, true, 57);
                    break;
                case Festival.Meteor:
                    Act("Meteor", e.Meteor ? "Đi nhặt thiên thạch" : "Đã nhặt", 263, 173, 462, Game.WalkToMeteor, e.Meteor, true, 57);
                    break;
                case Festival.Contest:
                    Ranking();
                    break;
                case Festival.Invasion:
                    Line("Đã trấn " + J.killsInEvent + " / 3  ·  Thưởng 4 quặng, 1 hương và 150 nguyên thạch", 45, 165, 896, 74, 20, true, Ui.Mint, true);
                    break;
                default:
                    Act("Back to event", "Trở về vườn", 263, 173, 462, Close, true, true, 57);
                    break;
            }
            Demons();
            Lords();
        }

        // When the great demons come, how to call them and what their last visit broke.
        void Demons()
        {
            var raid = Farm.Raid;
            bool open = S.level >= Raid.From;
            string time = Herbs.Time(J.raidLeft), state;
            switch (J.raid)
            {
                case RaidPhase.Warning: state = "Sẽ tới sau " + time; break;
                case RaidPhase.Assault: state = "Còn " + raid.Standing + " con   ·   Phá vườn sau " + time; break;
                case RaidPhase.Fury: state = "Còn " + raid.Standing + " con cuồng nộ   ·   Bỏ đi sau " + time; break;
                default: state = !open ? "Bắt đầu từ cấp " + Raid.From : J.raidIn > 0 ? "Lần tới sau " + Herbs.Time(J.raidIn) : "Sắp kéo tới"; break;
            }
            bool here = J.raid != RaidPhase.None;
            Paper(0, 280, 990, 106, here);
            Picture(Art.Symbol(Glyph.Monster), 14, 291, 84);
            Head("Đại yêu", 112, 283, 124, here);
            Line(state, 240, 285, 420, 40, 18, true, here ? Ui.Coral : Ui.Ink);
            Line("Kéo tới 4–5 con, cao hơn bạn 4–5 cấp và là nguồn linh tinh duy nhất. Hạ hết trước khi chúng phá vườn được thêm " + Raid.CleanBonus + " linh tinh.",
                112, 325, 548, 54, 16, false, here ? Ui.Cream : Ui.Stone);
            int bill = Raid.Bill(S), least = Raid.Ruined(S) > 0 ? Raid.PlotPrice(S) : Raid.FurnacePrice(S);
            Act("Call raid", raid.CallWait > 0 && open && !here ? "Khiêu chiến sau " + Herbs.Time(raid.CallWait) : "Khiêu chiến ngay", 680, 289, 296, Game.CallRaid, raid.CanCall, false, 42);
            Act("Mend all", bill > 0 ? "Sửa hết   ·   " + Ui.Number(bill) + " nguyên thạch" : "Vườn và lò còn nguyên", 680, 337, 296, Game.MendAll, bill > 0 && S.stones >= least, true, 42);
        }

        // What it is on the first line, what it costs on the second.
        void Offer(Phenomena e, int index)
        {
            string what = index == 0 ? "2 hạt " + Herbs.All[e.Offer].Name : index == 1 ? "4 tinh quặng" : index == 2 ? "2 nén hương" : Companions.Relics[J.rareItem];
            int price = Phenomena.Price(index);
            if (index == 0 && J.Discovered(e.Offer)) what = "1 hạt " + Herbs.All[e.Offer].Name;
            bool sold = (J.stockFlags & (1 << index)) != 0 || index == 3 && J.Marked(J.rareItem);
            Act("Event offer " + index, sold ? (index == 3 ? "Đã có ấn Vân Du" : "Đã bán") : what + "\n" + price + " nguyên thạch", 20 + 240 * index, 160, 229,
                () => Say(e.Trade(index)), !sold && S.stones >= price, true, 78);
        }

        // The best batch of the player among the three rivals, best first.
        void Ranking()
        {
            int own = Phenomena.Place(S), rival = Phenomena.Rivals.Length;
            for (int place = 1; place <= Phenomena.Rivals.Length + 1; place++)
            {
                bool me = place == own;
                if (!me) rival--;
                float x = 20 + 240 * (place - 1);
                Ui.Box(body, x, 126, 229, 62, me ? Ui.Gold : Ui.Teal, true);
                Line(place + ".  " + (me ? Game.DisplayName : Phenomena.Rivals[rival]), x + 12, 128, 205, 31, 17, true, me ? Ui.Ink : Ui.Cream);
                Line(me ? J.contestBest == 0 ? "Chưa nộp bài" : J.contestBest + " điểm" : Phenomena.Rival(S, rival) + " điểm", x + 12, 157, 205, 28, 16, false, me ? Ui.Ink : Ui.Pale);
            }
            bool won = own == 1;
            Line(won ? "Bạn đứng đầu đại hội và đã nhận đủ thưởng." : "Mỗi hạng vượt qua thưởng 1 quặng và 50 nguyên thạch. Hạng nhất thêm 1 hương.", 24, 198, 590, 58, 17, false, Ui.Mint);
            Act("Contest", J.contestBest == 0 ? "Đến lò dự thi" : won ? "Đã đứng đầu" : "Luyện mẻ tốt hơn", 640, 200, 320, () => Go(JourneyTab.Alchemy), !won, true, 54);
        }

        void Lords()
        {
            Head("Trấn thủ bốn mùa", 0, 391, 490);
            Line("Đã hạ " + Journey.Bits(J.bosses) + " / 4   ·   Mỗi mùa thắng một lần", 515, 395, 475, 37, 18, true, Ui.Stone);
            for (int i = 0; i < 4; i++)
            {
                bool now = i == (int)Farm.Sky.Season;
                int x = 250 * i;
                Paper(x, 436, 240, 88, now);
                Picture(Art.SpiritArt(24+i), x+5, 441, 78);
                Line(Foe.Lords[i+1], x+88, 445, 146, 36, 18, true, now ? Ui.LightGold : Ui.Teal);
                Line(Herbs.Name((Season)i) + ((J.bosses & (1 << i)) != 0 ? "  ·  Đã hạ" : ""), x+88, 481, 146, 30, 15, true, now ? Ui.Cream : Ui.Stone);
            }
            string prompt = S.level < 5 ? "Mở ở cấp 5" : S.HasFoes ? "Trấn hết yêu quái trước" : J.raid != RaidPhase.None ? "Đại yêu sắp tới" :
                !Farm.Battle.CanDuel ? "Chờ mùa sau" : "Gọi trấn thủ mùa " + Herbs.Name(Farm.Sky.Season);
            Line("Phần thưởng: 8 quặng, " + (Farm.Hero.AtPeak ? "2 hương" : "1 " + Alchemy.GatePill(S.level) + ", 1 hương") + " và tu vi.", 7, 533, 533, 72, 18);
            Act("Challenge", prompt, 565, 540, 425, Game.Challenge, Farm.Battle.CanDuel, true, 58);
        }
    }
}
