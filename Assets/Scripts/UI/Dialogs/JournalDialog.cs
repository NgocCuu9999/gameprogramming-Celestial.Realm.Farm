using System;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    public enum JourneyTab { Story, Formations, Alchemy, Pets, Relics, Events, Realm, Path, Awards, Sect }

    // A shared navigation rail keeps every system one click away. Only the fire gauge is updated per frame.
    public sealed partial class JournalDialog : Dialog
    {
        static readonly string[] Names = { "Cốt truyện", "Trận pháp", "Luyện đan", "Linh thú", "Pháp bảo", "Thiên biến", "Cảnh giới", "Đạo tu", "Thành tựu", "Tông môn" };
        static readonly string[] Hints = {
            "Bạch Mi ghi lại việc bạn làm, kể cả khi bạn chưa mở chương tiếp theo.",
            "Tưới đủ ba ô để nối trận. V kích hoạt Liệt Hỏa và Thiên Lôi. Khóa hàng để giữ khi nhấn Q.",
            "",
            "Cho ăn dùng một mật linh trước, nếu hết sẽ dùng một dược liệu rẻ nhất.",
            "Mang tối đa 3 pháp bảo. Tìm tinh quặng khi trấn yêu hoặc nhặt thiên thạch.",
            "Kỳ ngộ và đại yêu chỉ đếm giờ khi bạn đang ở vườn. I mở nhanh trang này.",
            "Mỗi cảnh giới có 9 tầng rồi tới viên mãn. Đầy tu vi và có đúng đan, bạn độ kiếp lên cảnh giới kế tiếp.",
            "Mỗi 5 cấp từ Trúc Cơ được 1 điểm, tối đa 4. Nhấn K để dùng tuyệt kỹ đã học.",
            "Mỗi thành tựu tặng một lần 3 tinh quặng, 2 mật linh, 1 hương và 500 điểm.",
            "Khai tông ở cấp 201. Mỗi đệ tử có thể nhận một việc và đổi việc bất kỳ lúc nào."
        };

        Journey J => S.journey;
        RectTransform body;
        public JourneyTab Page { get; private set; }
        public JournalDialog(GardenController game) : base(game) { }
        public void SetPage(JourneyTab tab)
        {
            choosingHerb = false;
            Page = tab;
        }
        public override void Opened()
        {
            if (Game.Nearest >= 0)
                line = Game.Nearest < 9 ? Game.Nearest / 3 : 5 + Beds.Of(Game.Nearest);
            line = Mathf.Clamp(line, 0, 5 + S.expansions);
            selectedPath = J.path == PathKind.None ? PathKind.Sword : J.path;
        }

        public override void Turn(int step)
        {
            if (Farm.Alchemy.Running) return;
            if (choosingHerb) { herbPage = Mathf.Clamp(herbPage + step, 0, lastHerbPage); Redraw(); return; }
            if (Page == JourneyTab.Awards) { awardPage = Mathf.Clamp(awardPage + step, 0, 1); Redraw(); return; }
            int to = Mathf.Clamp((int)Page + step, 0, Names.Length - 1);
            if (to != (int)Page) Game.Journal((JourneyTab)to);
        }

        static Sprite TabIcon(int i)
        {
            switch ((JourneyTab)i)
            {
                case JourneyTab.Story: return Art.Item(Icon.Scroll);
                case JourneyTab.Formations: return Art.SpiritArt(44);
                case JourneyTab.Alchemy: return Art.Symbol(Glyph.Cauldron);
                case JourneyTab.Pets: return Art.SpiritArt(0);
                case JourneyTab.Relics: return Art.SpiritArt(18);
                case JourneyTab.Events: return Art.SpiritArt(35);
                case JourneyTab.Realm: return Art.Symbol(Glyph.Storm);
                case JourneyTab.Path: return Art.Symbol(Glyph.Meditate);
                case JourneyTab.Awards: return Art.Symbol(Glyph.Star);
                default: return Art.Symbol(Glyph.Crown);
            }
        }

        protected override void Build(string notice)
        {
            var card = Open("Journal", "Tiên lộ   ·   " + Names[(int)Page], 1320, 832);
            Purse(card);
            Ui.IconImage(card, Art.SpiritArt(46), 980, 27, 41);
            Ui.Fit(Ui.Label(card, "×" + Ui.Number(J.cores), 1024, 26, 78, 44, 19, Ui.Dark, true), 13);
            Ui.IconImage(card, Art.SpiritArt(35), 1105, 27, 42);
            Ui.Fit(Ui.Label(card, "×" + Ui.Number(J.ore), 1152, 26, 84, 44, 19, Ui.Dark, true), 13);
            for (int i = 0; i < Names.Length; i++)
            {
                JourneyTab tab = (JourneyTab)i;
                bool chosen = tab == Page;
                float y = 115 + i * 62;
                var button = Ui.Button(card, "Tab " + i, Names[i], 34, y, 222, 53,
                    () => Game.Journal(tab), chosen ? Ui.Dark : Ui.Paper, chosen ? Ui.LightGold : Ui.Dark, 20, TabIcon(i));
                bool flag = (tab == JourneyTab.Story && Farm.Chronicle.Complete) || (tab == JourneyTab.Events && (J.festival != Festival.None || J.raid != RaidPhase.None || Raid.Bill(S) > 0)) ||
                    (tab == JourneyTab.Realm && Farm.Hero.Waiting);
                if (flag && !chosen) Ui.Image(button.transform, "New", Art.Circle, 202, 5, 13, 13, Ui.Red);
                button.interactable = !Farm.Alchemy.Running;
            }
            Ui.Image(card, "Margin", null, 272, 117, 2, 605, Ui.Line);
            body = Ui.Rect(card, "Page content", 294, 114, 990, 618);
            switch (Page)
            {
                case JourneyTab.Story: Story(); break;
                case JourneyTab.Formations: Formations(); break;
                case JourneyTab.Alchemy: Workshop(); break;
                case JourneyTab.Pets: Pets(); break;
                case JourneyTab.Relics: Relics(); break;
                case JourneyTab.Events: Events(); break;
                case JourneyTab.Realm: Realm(); break;
                case JourneyTab.Path: Paths(); break;
                case JourneyTab.Awards: Awards(); break;
                case JourneyTab.Sect: Sect(); break;
            }
            Ui.Divider(card, 34, 747, 1252);
            Ui.Button(card, "Return to garden", Farm.Alchemy.Running ? "Hủy mẻ đan" : "Về vườn   Esc", 34, 761, 222, 48, Close, Ui.Teal, Ui.Cream, 19);
            bool contest = J.festival == Festival.Contest && Phenomena.Place(S) > 1;
            string hint = Page == JourneyTab.Alchemy ? contest ? "Đại hội còn " + Herbs.Time(J.eventLeft) + ". Mẻ luyện tay trên " +
                Phenomena.Rival(S, Phenomena.Rivals.Length - 1) + " điểm sẽ đứng đầu." : "Luyện tay thành công " + Farm.Alchemy.Needed + " lần cùng công thức để mở luyện tự động." : Hints[(int)Page];
            Ui.Notice(card, string.IsNullOrEmpty(notice) ? hint : notice, 282, 754, 1008, 62, 19);
        }

        void Say(string msg, bool leave = false) => Game.Record(msg, leave);
        void Go(JourneyTab page) => Game.Journal(page);
        void Paper(float x, float y, float width, float height, bool dark = false) =>
            Ui.Box(body, x, y, width, height, dark ? Ui.Dark : Ui.Paper);
        void Picture(Sprite icon, float x, float y, float side) => Ui.IconImage(body, icon, x, y, side);
        Text Line(string text, float x, float y, float width, float height = 34, int size = 19, bool bold = false, Color? color = null, bool center = false)
        {
            var label = Ui.Label(body, text, x, y, width, height, size, color ?? Ui.Ink, bold, center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft);
            Ui.Fit(label, Mathf.Max(13, size - 5));
            return label;
        }
        void Head(string text, float x, float y, float width, bool inverse = false) =>
            Line(text, x, y, width, 43, 25, true, inverse ? Ui.LightGold : Ui.Teal);
        Button Act(string id, string label, float x, float y, float w, Action click, bool available = true, bool gold = false, float h = 51)
        {
            var button = Ui.Button(body, id, label, x, y, w, h, click, gold ? Ui.Gold : Ui.Teal, gold ? Ui.Ink : Ui.Cream, 19);
            if (!available)
            {
                // Keep captions legible against both ink and parchment.
                button.interactable = false;
                button.image.color = Art.ColorOf("E2DDC8");
                var colors = button.colors;
                colors.disabledColor = Color.white;
                button.colors = colors;
                button.GetComponentInChildren<Text>().color = Art.ColorOf("57655C");
            }
            return button;
        }
        void Choose(string id, string label, float x, float y, float w, bool active, Action click, float h = 46, Sprite icon = null) =>
            Ui.Chip(body, id, label, x, y, w, h, active, click, 18, icon);

        int awardPage;
        void Story()
        {
            int n = J.chapter;
            bool final = n >= Chronicle.StoryCount;
            int portrait = final ? 12 : new[] { 0, 0, 29, 30, 0, 31, 29, 0, 31, 0, 32 }[n];
            Paper(0, 0, 990, 294, true);
            Ui.Image(body, "Halo", Art.Circle, 28, 28, 226, 226, Ui.Alpha(Ui.Mint, .14f));
            Picture(Art.SpiritArt(portrait), 39, 31, 205);
            Line(final ? "HỒI KẾT    /    Bạch Mi" : "CHƯƠNG " + (n + 1) + " / 11     ·     " + Chronicle.Speakers[n], 286, 22, 661, 37, 18, true, Ui.Mint);
            Line(final ? "Ngày dược cốc nở hoa" : Chronicle.Titles[n], 286, 62, 665, 53, 32, true, Ui.LightGold);
            Line(final ? "Từ chín ô đất ngày ấy, giờ đã có người nối nghiệp. Mỗi khi gió về, vẫn nghe tiếng chuông của Bạch Mi dưới tán sen. Bạn có thể tiếp tục chăm vườn và dẫn dắt Linh Dược Tông." :
                Chronicle.Lines[n], 286, 119, 660, 104, 21, false, Ui.Cream);
            for (int i = 0; i < Chronicle.StoryCount; i++) Ui.Capsule(body, 288 + 59 * i, 253, 49, 8, i < n ? Ui.Gold : i == n ? Ui.Mint : Ui.Teal);
            Paper(0, 308, 990, 110);
            Head(final ? "Tiên Đế khai tông" : Farm.Chronicle.Complete ? "Đã đủ điều kiện" : "Đang thực hiện", 24, 317, 605);
            Line(final ? "Mở Tông môn để tiếp tục phân công đệ tử." : "Thưởng " + (30 * (n + 1)) + " nguyên thạch, 2 tinh quặng và 1 nén hương.", 24, 360, 650, 40);
            if (!final && Farm.Chronicle.Complete)
                Act("Advance story", "Nhận thưởng", 704, 336, 258, () => Say(Farm.Chronicle.Advance()), true, true);
            else
            {
                JourneyTab target = final ? JourneyTab.Sect : new[] { JourneyTab.Story, JourneyTab.Formations, JourneyTab.Alchemy, JourneyTab.Relics, JourneyTab.Pets, JourneyTab.Events, JourneyTab.Realm, JourneyTab.Formations, JourneyTab.Events, JourneyTab.Realm, JourneyTab.Sect }[n];
                Act("Story goal", final ? "Tông môn" : n == 0 ? "Đến vườn" : n == 7 ? "Mở Dược Phổ" : Names[(int)target],
                    704, 336, 258, () => { if (n == 0) Close(); else if (n == 7) Game.Show(Window.Herbal); else Go(target); });
            }
            string[] stats = { "Đã thu hoạch", "Dị chủng", "Trấn thủ", "Thành tựu" };
            string[] values = { Farm.Chronicle.Species + " / " + Herbs.Count, Journey.Bits(J.discoveries) + " / 12", Journey.Bits(J.bosses) + " / 4", Journey.Bits(J.achievements) + " / " + Chronicle.Awards.Length };
            Sprite[] icons = { Art.Item(Icon.Basket), Art.Crop(215), Art.SpiritArt(24), Art.Symbol(Glyph.Star) };
            for (int i = 0; i < 4; i++)
            {
                int x = 250 * i;
                Paper(x, 433, 240, 176);
                Picture(icons[i], x + 84, 438, 72);
                Line(stats[i], x + 8, 515, 224, 34, 18, true, Ui.Stone, true);
                Line(values[i], x + 8, 549, 224, 49, 26, true, Ui.Dark, true);
            }
        }

        void Awards()
        {
            for (int n = 0; n < 7; n++)
            {
                int id = n + 7 * awardPage;
                bool ready = Farm.Chronicle.Earned(id), got = (J.achievements & (1 << id)) != 0;
                int y = n * 78;
                Paper(0, y, 990, 69);
                Picture(Art.Symbol(got ? Glyph.Crown : ready ? Glyph.Gift : Glyph.Star), 13, y + 6, 55);
                Line(Chronicle.Awards[id], 80, y, 290, 69, 21, true, Ui.Teal);
                Line(Chronicle.Requirements[id], 385, y, 389, 69);
                Act("Claim " + id, got ? "Đã nhận" : "Nhận thưởng", 790, y + 10, 180, () => Say(Farm.Chronicle.Claim(id)), ready && !got, ready && !got, 48);
            }
            Act("Previous awards", "<", 320, 557, 72, () => Turn(-1), awardPage > 0);
            Line("Trang " + (awardPage + 1) + " / 2", 398, 557, 194, 50, 20, true, Ui.Dark, true);
            Act("Next awards", ">", 598, 557, 72, () => Turn(1), awardPage < 1);
        }
    }
}
