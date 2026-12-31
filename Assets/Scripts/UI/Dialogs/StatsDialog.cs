using System;
using UnityEngine;

namespace CelestialFarm
{
    // The six attributes with their buttons on the left, everything that follows from them on the right.
    public sealed class StatsDialog : Dialog
    {
        public StatsDialog(GardenController game) : base(game) { }

        protected override void Build(string notice)
        {
            var card = Open("Attributes", "Bảng thuộc tính", 1180, 800);
            var hero = Farm.Hero;
            Ui.Label(card, "Cấp " + S.level + "  ·  " + Cultivator.Title(S.level), 44, 106, 420, 42, 22, Ui.Dark, true);
            Ui.Box(card, 470, 106, 226, 42, S.traitPoints > 0 ? Ui.Gold : Ui.Paper, true);
            Ui.Center(card, "Còn " + S.traitPoints + " điểm", 470, 105, 226, 42, 20, Ui.Deep, true);
            foreach (Trait trait in Enum.GetValues(typeof(Trait))) Row(card, trait);
            Summary(card, hero);
            Ui.Available(Ui.Button(card, "Forget", "Tẩy điểm  ·  " + Ui.Number(hero.ResetPrice), 40, 730, 300, 50, Game.Forget, Ui.Dark, Ui.Cream, 19,
                Art.Item(Icon.Stone)), hero.SpentPoints > 0 && S.stones >= hero.ResetPrice);
            Ui.Button(card, "Return", "Về vườn", 932, 730, 208, 50, Close);
            Ui.Notice(card, notice.Length > 0 ? notice : S.traitPoints > 0 ? "Chọn thuộc tính muốn nâng." : "Mỗi cấp tặng 3 điểm. Diệt yêu quái và hái cây để lên cấp.",
                350, 730, 572, 50, 18);
        }

        void Row(Transform card, Trait trait)
        {
            int i = (int)trait, value = S.traits[i];
            float y = 160 + 92 * i;
            bool can = S.traitPoints > 0 && value < Cultivator.TraitLimit;
            Ui.Box(card, 40, y, 656, 85, Ui.Paper, true);
            Ui.IconImage(card, Art.Symbol(Glyph.Body + i), 50, y + 9, 66);
            Ui.Label(card, Cultivator.Name(trait), 130, y + 8, 180, 36, 22, Ui.Dark, true);
            Ui.Fit(Ui.Label(card, Cultivator.Note(trait), 130, y + 44, 330, 32, 16, Ui.Stone), 12);
            Ui.Center(card, value.ToString(), 452, y + 10, 84, 64, 32, Ui.Teal, true);
            Ui.Available(Ui.Button(card, "Raise " + i, "+1", 540, y + 16, 68, 54, () => Game.Raise(trait, 1), Ui.Teal, Ui.Cream, 22), can);
            Ui.Available(Ui.Button(card, "Raise five " + i, "+5", 616, y + 16, 68, 54, () => Game.Raise(trait, 5), Ui.Jade, Ui.Cream, 22), can);
        }

        void Summary(Transform card, Cultivator hero)
        {
            const float x = 720, w = 420;
            Ui.Box(card, x, 106, w, 604, Ui.Cream);
            Ui.Center(card, "Chỉ số hiện tại", x, 114, w, 38, 21, Ui.Dark, true);
            string[] names =
            {
                "Sinh lực tối đa", "Hồi máu mỗi giây", "Công kích", "Thời gian mỗi đòn", "Chí mạng", "Phòng ngự", "Né tránh", "Tốc độ đi",
                "Tu vi nhận được", "Tốc độ hồi kỹ năng", "Tốc độ cây lớn", "Cơ hội hái đôi", "Yêu quái đã trấn", "Cây đã hái",
                "Đạo tu", "Pháp bảo đang mang"
            };
            var j = S.journey;
            string[] values =
            {
                Ui.Number(hero.MaxHealth), Decimal(hero.Recovery), Ui.Number(hero.Attack), Decimal(hero.StrikeDelay) + "s", Percent(hero.Critical),
                Ui.Number(hero.Defence), Percent(hero.Dodge), Decimal(hero.Speed), Percent(hero.ExperienceFactor),
                Percent(hero.CooldownFactor), Percent(hero.GrowthFactor), Percent(hero.DoubleHarvest), Ui.Number(S.repelled), Ui.Number(S.harvests),
                j.path == PathKind.None ? S.level < 21 ? "Mở ở cấp 21" : "Chưa chọn" : Ascension.Paths[(int)j.path] + ", " + Journey.Bits(j.skills) + "/4 chiêu",
                Journey.Bits(j.equipped) + " / 3 món"
            };
            for (int i = 0; i < names.Length; i++) Fact(card, names[i], values[i], x + 26, 155 + 34 * i, w - 52);
        }
    }
}
