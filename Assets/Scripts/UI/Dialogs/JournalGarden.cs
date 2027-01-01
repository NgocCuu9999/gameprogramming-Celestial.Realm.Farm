using System;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    public sealed partial class JournalDialog
    {
        int line = 1, pattern;
        Formula recipe;
        int catalyst = -1, herbPage, lastHerbPage;
        bool choosingHerb;
        readonly System.Collections.Generic.List<int> ingredients = new System.Collections.Generic.List<int>();
        RectTransform fireZone, needle, hold;
        Text heatReading, timerText, readyText;
        Button seal;
        Meter timer;

        void Formations()
        {
            int active = Arrays.Active(S);
            for (int i = 0; i < Arrays.Names.Length; i++)
            {
                int type = i, y = i * 103;
                bool live = (active & (1 << i)) != 0;
                var bg = Ui.Image(body, "Pattern " + i, Art.Panel, 0, y, 452, 95, pattern == i ? Ui.Dark : Ui.Paper);
                Ui.Bind(bg, () => { pattern = type; Redraw(); });
                Picture(Art.SpiritArt(40 + i), 10, y + 11, 72);
                Line(Arrays.Names[i], 91, y + 8, 191, 39, 22, true, pattern == i ? Ui.LightGold : Ui.Teal);
                Line(live ? "Đang hoạt động" : (J.learnedArrays & (1 << i)) != 0 ? "Đã từng lập" : "Chưa lập", 91, y + 49, 200, 31, 16, true, pattern == i ? Ui.Mint : Ui.Stone);
                for (int k = 0; k < 3; k++) Picture(Art.Crop(Arrays.Seed(i, k)), 288 + k * 51, y + 21, 50);
            }
            Paper(466, 0, 524, 612);
            Head(Arrays.Names[pattern] + (pattern == 5 ? " Đại Trận" : " Trận"), 489, 14, 481);
            Line(Arrays.Notes[pattern], 489, 60, 480, 51, 19);
            Ui.Divider(body, 489, 117, 477);
            int last = 5 + S.expansions;
            Act("Prev line", "<", 490, 137, 55, () => { line = line == 0 ? last : line - 1; Redraw(); });
            Act("Next line", ">", 912, 137, 55, () => { line = line == last ? 0 : line + 1; Redraw(); });
            Line(Arrays.Label(line) + (line < 6 ? "   ·   Vườn chính" : ""), 549, 134, 359, 54, 21, true, Ui.Dark, true);
            for (int i = 0; i < 3; i++)
            {
                int kind = Arrays.Seed(pattern, i), x = 489 + 162 * i;
                var p = S.plots[Arrays.At(line, i)];
                bool match = p.kind == kind;
                Ui.Box(body, x, 205, 151, 159, Ui.Cream);
                Picture(Art.Crop(kind), x + 34, 208, 84);
                Line(Herbs.All[kind].Name, x + 3, 291, 145, 31, 17, true, Ui.Dark, true);
                Line(p.broken ? "Đất vỡ" : p.kind < 0 ? "Trống" : !match ? "Vướng cây" : !p.watered ? "Cần tưới" : "Đã nối",
                    x + 3, 322, 145, 29, 16, true, match && p.watered ? Ui.Teal : Ui.Red, true);
            }
            int current = Arrays.Pattern(S, line);
            bool keep = (J.protectedRows & (1 << line)) != 0;
            Line(current < 0 ? "Gieo đúng mẫu, tưới đủ ba ô để nối trận." : Arrays.Names[current] + " đang sáng" + (keep ? "   ·   Đã khóa Q" : ""), 490, 376, 476, 54, 18, true, Ui.Teal, true);
            Act("Inscribe", "Gieo ô còn thiếu", 489, 448, 229, () => Say(Arrays.Inscribe(S, line, pattern)), current < 0);
            Act("Protect", keep ? "Mở khóa Q" : "Khóa khi thu Q", 733, 448, 233, () => {
                Arrays.Protect(S, line);
                Say(keep ? "Đã bỏ khóa. Q có thể thu hàng này." : "Q sẽ bỏ qua hàng này. Hái bằng tay vẫn tháo trận.");
            }, current >= 0, keep);
            Act("Ignite", "V   ·   " + (J.arrayWait > 0 ? "Hồi " + Herbs.Time(J.arrayWait) : "Kích hoạt trận công kích"), 489, 524, 477,
                () => { Close(); Game.Discharge(); }, (active & 9) != 0 && J.arrayWait <= 0, true, 59);
        }

        void Workshop()
        {
            var a = Farm.Alchemy;
            if (a.Running) { Fire(); return; }
            if (choosingHerb) { Ingredients(); return; }
            for (int i = 0; i < Alchemy.Count; i++)
            {
                var item = (Formula)i;
                int y = 92 * i;
                bool selected = recipe == item;
                var bg = Ui.Image(body, "Formula " + i, Art.Panel, 0, y, 353, 83, selected ? Ui.Dark : Ui.Paper);
                Ui.Bind(bg, () => { recipe = item; catalyst = -1; Redraw(); });
                Picture(item == Formula.Ascent ? GatePill(S.level) : Art.Symbol(new[] { Glyph.Storm, Glyph.Meditate, Glyph.Gift, Glyph.Guard, Glyph.Essence, Glyph.Gale }[i]), 12, y + 10, 61);
                Line(a.Name(item), 85, y + 6, 254, 38, 21, true, selected ? Ui.LightGold : Ui.Dark);
                Line(J.mastery[i] >= a.Needed ? "Đã thành thạo" : "Luyện tay " + J.mastery[i] + " / " + a.Needed, 85, y + 44, 246, 29, 17, false, selected ? Ui.Mint : Ui.Stone);
            }
            Act("Basic furnace", "Công thức cơ bản", 0, 560, 353, () => Game.Show(Window.Furnace));
            Paper(368, 0, 622, 611);
            Head(a.Name(recipe), 395, 16, 560);
            Line(Alchemy.Effects[(int)recipe], 395, 60, 570, 54);
            Ui.Divider(body, 396, 119, 560);
            for (int k = 0; k < 4; k++)
            {
                int x = 390 + k * 146, need = a.Need(recipe, k);
                int have = k == 3 ? J.cores : S.stock[k];
                PaperIngredient(x, need == 0, k == 3 ? Art.SpiritArt(46) : Art.Crop(k));
                Line(k == 3 ? "Yêu đan" : Herbs.All[k].Name, x, 228, 137, 31, 16, true, Ui.Ink, true);
                Line(need > 0 ? have + " / " + need : "Không cần", x, 260, 137, 30, 17, true, have < need ? Ui.Red : Ui.Teal, true);
            }
            Line("Dược dẫn tùy chọn", 397, 315, 416, 36, 20, true, Ui.Teal);
            if (catalyst >= 0 && a.Spare(recipe, catalyst) == 0) catalyst = -1;
            Line(catalyst < 0 ? "Tốn thêm 1 cây để dễ kết đan hơn." : Herbs.All[catalyst].Name + "   ×1    +" + Decimal(Alchemy.Aid(catalyst)) + " điểm", 397, 353, 367, 56);
            Act("Catalyst", catalyst < 0 ? "Chọn cây" : "Đổi cây", 774, 332, 180, () => { choosingHerb = true; herbPage = 0; Redraw(); });
            if (catalyst >= 0) Act("Clear catalyst", "Bỏ dược dẫn", 774, 390, 180, () => { catalyst = -1; Redraw(); }, true, true, 36);
            Line(J.furnaceDown ? "Đại yêu đã phá lò. Dựng lại rồi mới luyện tiếp được." :
                "Giữ Space hoặc nút Quạt lửa để tăng nhiệt. Thả để hạ nhiệt. Giữ kim trong vùng xanh rồi kết đan.", 397, 436, 560, 75, 18, J.furnaceDown, J.furnaceDown ? Ui.Red : Ui.Ink);
            if (J.furnaceDown)
            {
                int price = Raid.FurnacePrice(S);
                Act("Rebuild furnace", "Dựng lại lò đan   ·   " + Ui.Number(price) + " nguyên thạch", 394, 532, 563, Game.MendFurnace, S.stones >= price, true, 57);
                return;
            }
            bool enough = a.Enough(recipe, catalyst);
            Act("Manual batch", "Nhóm lửa", 394, 532, 270, () => { if (a.Start(recipe, catalyst)) Redraw(); }, enough, true, 57);
            Act("Auto batch", "Luyện tự động", 682, 532, 275, () => { if (a.Start(recipe, catalyst, true)) BatchDone(); }, enough && J.mastery[(int)recipe] >= a.Needed, false, 57);
        }

        void Ingredients()
        {
            const int perPage = 20;
            var a = Farm.Alchemy;
            ingredients.Clear();
            for (int k = 0; k < Herbs.Count; k++)
                if (a.Spare(recipe, k) > 0) ingredients.Add(k);
            lastHerbPage = Mathf.Max(0, (ingredients.Count - 1) / perPage);
            herbPage = Mathf.Clamp(herbPage, 0, lastHerbPage);
            Head("Dược dẫn   ·   " + a.Name(recipe), 0, 0, 980);
            Line("Chọn thêm một cây ngoài công thức. Số trong ngoặc là lượng còn dư. Bậc càng cao, điểm hỗ trợ càng lớn.", 0, 42, 980, 56, 18);
            if (ingredients.Count == 0)
                Line("Chưa có cây dư. Bạn vẫn có thể luyện theo công thức gốc.", 0, 249, 986, 100, 21, true, Ui.Teal, true);
            for (int i = 0; i < perPage && i + perPage * herbPage < ingredients.Count; i++)
            {
                int kind = ingredients[i + perPage * herbPage];
                int x = i % 4 * 250, y = 107 + (i / 4) * 86;
                bool selected = kind == catalyst;
                var bg = Ui.Image(body, "Ingredient " + kind, Art.Panel, x, y, 239, 78, selected ? Ui.Dark : Ui.Paper);
                Ui.Bind(bg, () => { catalyst = kind; choosingHerb = false; Redraw(); });
                Picture(Art.Crop(kind), x + 5, y + 8, 62);
                Line(Herbs.All[kind].Name, x + 72, y + 5, 158, 34, 17, true, selected ? Ui.LightGold : Ui.Ink);
                Line("+" + Decimal(Alchemy.Aid(kind)) + " điểm   (" + Ui.Number(a.Spare(recipe, kind)) + ")", x + 72, y + 38, 158, 33, 16, false, selected ? Ui.Mint : Ui.Teal);
            }
            Act("Back to batch", "Quay lại", 0, 559, 240, () => { choosingHerb = false; Redraw(); });
            Act("Earlier ingredients", "<", 302, 559, 69, () => Turn(-1), herbPage > 0);
            Line("Trang " + (herbPage + 1) + " / " + (lastHerbPage + 1), 373, 559, 237, 50, 20, true, Ui.Teal, true);
            Act("Later ingredients", ">", 611, 559, 69, () => Turn(1), herbPage < lastHerbPage);
            Act("Skip catalyst", "Bỏ dược dẫn", 745, 559, 245, () => { catalyst = -1; choosingHerb = false; Redraw(); }, true, true);
        }

        void PaperIngredient(int x, bool faded, Sprite sprite)
        {
            var panel = Ui.Box(body, x, 140, 137, 165, Ui.Cream);
            var image = Ui.IconImage(panel.transform, sprite, 28, 6, 80);
            if (faded) image.color = Ui.Alpha(Color.white, .3f);
        }

        void Fire()
        {
            Paper(0, 0, 990, 611, true);
            Picture(Art.Symbol(Glyph.Cauldron), 47, 31, 135);
            Line(Farm.Alchemy.Name(recipe), 210, 35, 720, 54, 32, true, Ui.LightGold);
            Line("Giữ nút để tăng nhiệt. Khi thả tay, lửa dịu dần.", 210, 94, 710, 52, 20, false, Ui.Cream);
            heatReading = Line("", 62, 175, 860, 44, 23, true, Ui.Cream, true);
            Ui.Capsule(body, 65, 241, 860, 38, Ui.Deep);
            fireZone = Ui.Box(body, 0, 241, 100, 38, Ui.Jade, true).rectTransform;
            needle = Ui.Box(body, 0, 229, 12, 62, Ui.LightGold, true).rectTransform;
            Line("Lạnh", 64, 292, 185, 36, 18, false, Ui.Pale);
            Line("Quá lửa", 816, 292, 152, 36, 18, false, Ui.Coral);
            timerText = Line("", 64, 339, 850, 43, 21, true, Ui.LightGold, true);
            timer = new Meter(body, 64, 392, 860, 15, Ui.Gold, Ui.Deep);
            readyText = Line("", 64, 417, 860, 47, 19, false, Ui.Mint, true);
            hold = Act("Stoke", "Giữ Space   ·   Quạt lửa", 66, 495, 414, () => { }, true, true, 72).GetComponent<RectTransform>();
            seal = Act("Seal", "Kết đan   Enter", 510, 495, 414, () => { if (Farm.Alchemy.Seal() != Batch.None) BatchDone(); }, true, false, 72);
            ReadFire();
        }

        void ReadFire()
        {
            var a = Farm.Alchemy;
            float min = a.Center - a.Width, max = a.Center + a.Width;
            fireZone.anchoredPosition = new Vector2(65 + 8.6f * min, -241);
            fireZone.sizeDelta = new Vector2((max - min) * 8.6f, 38);
            needle.anchoredPosition = new Vector2(59 + 8.6f * a.Heat, -229);
            heatReading.text = "Nhiệt " + Mathf.RoundToInt(a.Heat) + "°    /    Vùng tốt " + (int)min + "° – " + (int)max + "°";
            heatReading.color = a.InRange ? Ui.Mint : Ui.Coral;
            timer.Set(a.TimeLeft / Alchemy.Duration);
            timerText.text = "Còn " + Decimal(a.TimeLeft) + " giây     ·     Đúng nhiệt " + Decimal(a.InZone) + " giây";
            seal.interactable = a.TimeLeft <= 3;
            readyText.text = a.TimeLeft > 3 ? "Nhiệt mục tiêu sẽ tăng giữa mẻ. Sau 4 giây có thể kết đan sớm." :
                "Giữ đúng nhiệt ít nhất 2,7 giây. Trên 5,6 giây và kết trong vùng xanh cho mẻ hoàn mỹ.";
        }

        public void TickFire(float dt)
        {
            var a = Farm.Alchemy;
            if (!a.Running || !hold) return;
            bool pressing = Input.GetKey(KeyCode.Space) || (Input.GetMouseButton(0) && RectTransformUtility.RectangleContainsScreenPoint(hold, Input.mousePosition));
#if UNITY_EDITOR || CELESTIAL_CAPTURE
            if (Controls.FireAssist) pressing = a.Heat < a.Center;
            else
#endif
            if (!Application.isFocused) return;
            a.Tick(Mathf.Min(dt, .15f), pressing);
            if (a.Running && Controls.Down(KeyCode.Return)) a.Seal();
            if (a.Running) ReadFire();
            else BatchDone();
        }

        void BatchDone()
        {
            catalyst = -1;
            var a = Farm.Alchemy;
            SoundBus.Play(a.Result == Batch.Failed ? Cue.Bruise : Cue.Magic);
            string result = a.Result == Batch.Failed ? "Hỏng mẻ. Hãy giữ lửa trong vùng xanh lâu hơn." :
                a.Result == Batch.Perfect ? "Hoàn mỹ! Nhận gấp đôi hiệu quả." : "Kết đan thành công.";
            if (a.Points > 0 && J.festival == Festival.Contest)
                result += a.Result == Batch.Failed ? "" : " Được " + a.Points + " điểm, đang đứng hạng " + Phenomena.Place(S) + ".";
            Say(a.Name(recipe) + "   ·   " + result);
        }
    }
}
