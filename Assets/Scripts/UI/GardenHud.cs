using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    public sealed class GardenHud : MonoBehaviour
    {
        sealed class Slot
        {
            public Image bg, icon;
            public Text label, count;
        }
        sealed class PlotBadge
        {
            public RectTransform bar;
            public Image fill, symbol;
            public Text remaining;
            public int seconds = -1;
        }

        public RectTransform Overlay { get; private set; }
        public RectTransform Modals { get; private set; }
        GardenController game;
        FarmState state;
        RectTransform root, toast, hintPanel;
        Text rank, xp, stones, points, quest, goal, toastLabel, hint, threat, basket, rightPlot;
        Image xpFill, goalFill;
        readonly Image[] hearts = new Image[5];
        readonly Slot[] seeds = new Slot[3];
        readonly PlotBadge[] badges = new PlotBadge[15];
        readonly RectTransform[] corners = new RectTransform[4];
        readonly RectTransform[] extensions = new RectTransform[2];
        Slot action, wind, rain, ward, heal;
        float toastTime, nextTick;
        int drawVersion;
        string lastToast;

        public void Init(GardenController controller)
        {
            game = controller;
            state = game.State;
            root = Ui.Layer("Garden HUD");
            WorldBadges();
            TopBar();
            SideActions();
            Toolbar();
            Overlay = Ui.Rect(root, "Messages", 0, 0, 1600, 900);
            Modals = Ui.Rect(root, "Dialogs", 0, 0, 1600, 900);
            toast = Ui.Frame(root, "Notification", 449, 131, 702, 54, false, true);
            toastLabel = Ui.Center(toast, "", 15, 1, 672, 50, 21, Ui.LightGold, true);
            Ui.Fit(toastLabel, 16);
            toast.gameObject.SetActive(false);
        }

        void TopBar()
        {
            var profile = Ui.Frame(root, "Player", 24, 21, 368, 124);
            Ui.Image(profile, "Portrait frame", Art.Circle, 17, 18, 87, 87, Ui.Gold);
            Ui.Image(profile, "Portrait", Art.Circle, 20, 21, 81, 81, Ui.Teal);
            var head = Ui.Image(profile, "Herbalist", Art.Hero(0, 0), 28, 19, 65, 82, Color.white);
            head.preserveAspect = true;
            var name = Ui.Label(profile, game.DisplayName, 119, 10, 221, 32, 23, Ui.Cream, true);
            Ui.Fit(name, 11);
            for (int i = 0; i < hearts.Length; i++)
            {
                Ui.Image(profile, "Heart outline", Art.Heart, 117 + 34 * i, 43, 32, 31, Ui.Deep);
                hearts[i] = Ui.Image(profile, "Heart", Art.Heart, 119 + 34 * i, 43, 28, 27, Ui.Coral);
            }
            rank = Ui.Label(profile, "", 117, 70, 150, 26, 16, Ui.LightGold, true);
            xp = Ui.Label(profile, "", 253, 70, 92, 26, 16, Ui.Pale, true, TextAnchor.MiddleRight);
            Ui.Box(profile, 117, 99, 230, 10, Ui.Deep, true);
            xpFill = Ui.Box(profile, 119, 101, 226, 6, Ui.Mint, true);

            var order = Ui.Frame(root, "Quest", 527, 21, 546, 100);
            Ui.IconImage(order, Art.Item(Icon.Scroll), 19, 18, 63);
            quest = Ui.Label(order, "", 98, 9, 428, 36, 22, Ui.LightGold, true);
            goal = Ui.Label(order, "", 98, 43, 428, 30, 18, Ui.Cream);
            Ui.Box(order, 98, 78, 417, 8, Ui.Deep, true);
            goalFill = Ui.Box(order, 99, 79, 415, 6, Ui.Gold, true);
            Ui.Bind(Ui.Image(order, "Objectives", Art.Panel, 0, 0, 546, 100, Color.clear), () => game.Show(Window.Goals));

            var purse = Ui.Frame(root, "Currency", 1181, 21, 223, 98);
            Ui.IconImage(purse, Art.Item(Icon.Stone), 13, 17, 64);
            stones = Ui.Label(purse, "", 88, 10, 118, 42, 28, Ui.LightGold, true);
            points = Ui.Label(purse, "", 88, 51, 118, 32, 18, Ui.Cream);
            Ui.Fit(stones, 16);
            Ui.Fit(points, 13);
            RoundButton("Help", "?", 1422, 27, () => game.Show(Window.Guide));
            RoundButton("Pause", "II", 1505, 27, () => game.Show(Window.Pause));
        }

        void RoundButton(string name, string text, float x, float y, System.Action click)
        {
            var border = Ui.Image(root, "Rim", Art.Circle, x, y, 71, 71, Ui.Gold);
            Ui.Shadow(border, Ui.Alpha(Ui.Deep, .5f));
            var img = Ui.Image(root, name, Art.Circle, x + 3, y + 3, 65, 65, Ui.Dark);
            Ui.Center(img.transform, text, 0, -2, 65, 65, 29, Ui.Cream, true);
            Ui.Bind(img, click);
        }

        void SideActions()
        {
            Ui.Button(root, "Fox shop", "Dược Các", 169, 267, 172, 48,
                () => game.Show(Window.Market), Ui.Dark, Ui.LightGold, 20, Art.Item(Icon.Market));
            var bag = SideButton("Inventory", "Giỏ đồ", "B", Icon.Basket, 314, () => game.Show(Window.Inventory));
            Ui.Image(bag, "Badge", Art.Circle, 75, -9, 40, 40, Ui.Gold);
            basket = Ui.Center(bag, "", 75, -10, 40, 40, 19, Ui.Deep, true);
            Ui.Fit(basket, 12);
            SideButton("Shop", "Chợ", "M", Icon.Market, 462, () => game.Show(Window.Market));

            hintPanel = Ui.Frame(root, "Fox hint", 26, 542, 328, 151);
            Ui.IconImage(hintPanel, Art.Item(Icon.Fox), 14, 13, 56);
            threat = Ui.Label(hintPanel, "", 80, 20, 229, 37, 21, Ui.LightGold, true);
            hint = Ui.Label(hintPanel, "", 22, 67, 286, 70, 18, Ui.Pale);
            Ui.Fit(hint, 16);
        }

        Transform SideButton(string id, string title, string key, Icon icon, int y, System.Action click)
        {
            var side = Ui.Frame(root, id + " frame", 1454, y, 117, 126);
            var hit = Ui.Image(side, id, Art.Panel, 5, 5, 107, 116, Ui.Dark);
            Ui.IconImage(hit.transform, Art.Item(icon), 16, 4, 76);
            Ui.Center(hit.transform, title, 2, 76, 103, 34, 20, Ui.Cream, true);
            Ui.Key(hit.transform, key, -13, -6);
            Ui.Bind(hit, click);
            return side;
        }

        void Toolbar()
        {
            var tray = Ui.Frame(root, "Actions", 170, 754, 1260, 126);
            for (int i = 0; i < 3; i++)
            {
                int seed = i;
                seeds[i] = MakeSlot(tray, "Seed " + (i + 1), 17 + 122 * i, 113, Art.Seed(i),
                    (i + 1).ToString(), Herbs.All[i].ShortName, () => game.Select(seed));
            }
            action = MakeSlot(tray, "Act", 402, 190, Art.Item(Icon.Sprout), "E", "Gieo hạt", game.ActionAtPlayer);
            wind = MakeSlot(tray, "Wind", 610, 141, Art.Item(Icon.Wind), "Q", "Phong Thuật", game.Wind);
            rain = MakeSlot(tray, "Rain", 760, 141, Art.Item(Icon.Water), "R", "Vũ Thuật", game.Rain);
            ward = MakeSlot(tray, "Ward", 910, 173, Art.Item(Icon.Spirit), "Space", "Trấn Yêu", game.Ward);
            heal = MakeSlot(tray, "Pill", 1100, 142, Art.Item(Icon.Pill), "F", "Hồi phục", game.Heal);
            for (int i = 0; i < 3; i++) seeds[i].label.color = Ui.Cream;
            action.bg.color = Ui.Gold;
            action.label.color = Ui.Deep;
        }

        Slot MakeSlot(RectTransform tray, string id, int x, int width, Sprite sprite, string key, string label, System.Action click)
        {
            var box = Ui.Image(tray, id, Art.Pill, x, 15, width, 96, Ui.Teal);
            var icon = Ui.IconImage(box.transform, sprite, (width - 61) / 2f, 2, 61);
            Ui.Key(box.transform, key, 2, 2, key == "Space" ? 62 : 27);
            var count = Ui.Label(box.transform, "", width - 64, 4, 58, 26, 17, Ui.LightGold, true, TextAnchor.MiddleRight);
            var name = Ui.Center(box.transform, label, 3, 60, width - 6, 31, 18, Ui.Cream, true);
            Ui.Fit(name, 14);
            Ui.Bind(box, click);
            return new Slot { bg = box, icon = icon, label = name, count = count };
        }

        void WorldBadges()
        {
            var annotations = Ui.Rect(root, "Plot status", 0, 0, 1600, 900);
            for (int k = 0; k < 4; k++)
            {
                var c = Ui.Rect(annotations, "Selection", 0, 0, 25, 25);
                Ui.Box(c, k % 2 == 0 ? 0 : 19, 0, 6, 25, Ui.Cream, true);
                Ui.Box(c, 0, k < 2 ? 0 : 19, 25, 6, Ui.Cream, true);
                corners[k] = c;
            }
            for (int i = 0; i < badges.Length; i++)
            {
                Vector2 center = GardenMap.ToUi(game.map.Center(i));
                var badge = new PlotBadge();
                var row = Ui.Rect(annotations, "Plot " + i, center.x - 59, center.y + 30, 118, 27);
                badge.bar = row;
                Ui.Box(row, 0, 0, 118, 26, Ui.Alpha(Ui.Deep, .93f), true);
                badge.fill = Ui.Box(row, 5, 9, 70, 8, Ui.Mint, true);
                badge.remaining = Ui.Center(row, "", 76, -1, 38, 26, 14, Ui.Cream, true);
                badge.symbol = Ui.IconImage(annotations, Art.Item(Icon.Water), center.x + 15, center.y - 57, 43);
                badges[i] = badge;
            }
            for (int side = 0; side < 2; side++)
            {
                Vector2 center = GardenMap.ToUi(game.map.Center(side == 0 ? 5 : 9));
                var area = Ui.Rect(annotations, "Expansion " + side, center.x - 65, center.y - 178, 130, 356);
                extensions[side] = area;
                for (int j = 0; j < 3; j++)
                {
                    Ui.Box(area, 0, j * 130, 130, 96, Ui.Alpha(Ui.Teal, .18f), true);
                    for (int corner = 0; corner < 4; corner++)
                        Ui.Image(area, "Marker", Art.Sparkle, corner % 2 == 0 ? 0 : 116,
                            j * 130 + (corner < 2 ? 0 : 82), 14, 14, Ui.Alpha(Ui.Cream, .92f));
                }
                var price = Ui.Frame(area, "Land", 9, 138, 112, 80, false, true);
                var title = Ui.Center(price, "+ 3 ô", 0, 6, 112, 32, 19, Ui.Cream, true);
                if (side == 1) rightPlot = title;
                Ui.IconImage(price, Art.Item(Icon.Stone), 20, 39, 32);
                Ui.Center(price, side == 0 ? "60" : "90", 52, 37, 42, 32, 20, Ui.LightGold, true);
                Ui.Bind(Ui.Image(area, "Buy land", Art.Pill, 0, 0, 130, 356, Color.clear), () => game.Show(Window.Market));
            }
        }

        public void Refresh()
        {
            if (!root) return;
            int focus = game.Hovered >= 0 ? game.Hovered : game.Nearest;
            if (!state.Unlocked(focus)) focus = -1;
            for (int k = 0; k < corners.Length; k++)
            {
                corners[k].gameObject.SetActive(focus >= 0);
                if (focus < 0) continue;
                var p = GardenMap.ToUi(game.map.Center(focus));
                corners[k].anchoredPosition = new Vector2(p.x + (k % 2 == 0 ? -79 : 53), -p.y + (k < 2 ? 65 : -40));
            }
            for (int i = 0; i < badges.Length; i++) RefreshPlot(i);
            int version = state.score + state.health * 1000 + state.selected * 10000 + state.stones * 99 + state.pills * 76 +
                          game.Nearest * 135 + (state.hasSpirit ? 912 : 0) + (game.ThreatInRange ? 1 : 0) + state.StockCount;
            if (Time.unscaledTime < nextTick && version == drawVersion) return;
            nextTick = Time.unscaledTime + .1f;
            drawVersion = version;
            for (int i = 0; i < 5; i++) hearts[i].color = i < state.health ? Ui.Coral : Ui.Stone;
            rank.text = "Cấp " + state.Level + "  ·  " + state.Realm;
            xp.text = state.Level == 3 ? "Tối đa" : state.exp + " / " + state.NextLevel;
            Width(xpFill, 226 * Mathf.Clamp01((float)state.exp / state.NextLevel));
            points.text = state.score + " điểm";
            stones.text = state.stones.ToString();
            basket.text = state.StockCount.ToString();
            bool free = state.result == SeasonResult.FreePlay;
            quest.text = free ? "Chăm vườn tự do" : "Đơn hàng môn phái";
            goal.text = free ? "Vụ " + state.season + "   ·   Kỷ lục " + state.best + " điểm" :
                "Bán " + Mathf.Min(state.TotalSold, 12) + "/12 cây    ·    " + state.Varieties + "/3 loại    ·    Mở đất " + Mathf.Min(1, state.expansions) + "/1";
            Width(goalFill, 415 * (Mathf.Min(12, state.TotalSold) + state.Varieties + Mathf.Min(1, state.expansions)) / 16f);
            for (int i = 0; i < 2; i++) extensions[i].gameObject.SetActive(state.expansions <= i);
            rightPlot.text = state.expansions == 0 ? "Mở sau" : "+ 3 ô";
            for (int i = 0; i < 3; i++)
            {
                bool chosen = state.selected == i;
                seeds[i].bg.color = chosen ? Ui.Mint : Ui.Teal;
                seeds[i].label.color = chosen ? Ui.Deep : Ui.Cream;
                seeds[i].count.text = "×" + state.seeds[i];
                seeds[i].count.color = chosen ? Ui.Deep : Ui.LightGold;
            }
            ContextAction();
            Ability(wind, 2, state.windCooldown);
            Ability(rain, 3, state.rainCooldown);
            Ability(ward, 1, state.wardCooldown);
            ward.bg.color = game.ThreatInRange && state.wardCooldown <= 0 ? Ui.Red : Ui.Teal;
            heal.count.text = "×" + state.pills;
            UpdateHint();
        }

        void Ability(Slot skill, int level, float delay)
        {
            bool locked = state.Level < level;
            skill.count.text = locked ? "C." + level : delay > 0 ? Mathf.CeilToInt(delay) + "s" : "";
            skill.icon.color = locked || delay > 0 ? Ui.Alpha(Color.white, .42f) : Color.white;
            skill.bg.color = locked || delay > 0 ? Ui.Deep : Ui.Teal;
            skill.label.color = locked ? Ui.Silver : Ui.Cream;
        }

        void ContextAction()
        {
            int i = game.Nearest;
            string text;
            Icon icon;
            if (i < 0) { text = "Tương tác"; icon = Icon.Sprout; }
            else
            {
                switch (state.plots[i].Stage)
                {
                    case Stage.Empty: text = "Gieo hạt"; icon = (Icon)(4 + state.selected); break;
                    case Stage.Dry: text = "Tưới nước"; icon = Icon.Water; break;
                    case Stage.Ripe: text = "Thu hoạch"; icon = Icon.Basket; break;
                    default: text = "Xem tiến độ"; icon = Icon.Sprout; break;
                }
            }
            action.label.text = text;
            action.icon.sprite = Art.Item(icon);
        }

        void UpdateHint()
        {
            // Keep the player and pursuing spirit visible when crossing the bottom-left corner.
            var pos = game.player.Position;
            var enemy = game.Enemy ? game.Enemy.Position : Vector2.zero;
            bool inWay = pos.x < -4.04f && pos.y < -.65f || enemy.x < -4.04f && enemy.y < -.65f;
            hintPanel.anchoredPosition = inWay ? new Vector2(1246, -594) : new Vector2(26, -542);
            threat.color = state.hasSpirit ? Ui.Coral : Ui.LightGold;
            threat.text = state.hasSpirit ? "Yêu linh tới!" : "Bạch Mi";
            if (state.hasSpirit)
                hint.text = game.ThreatInRange ? "Nhấn Space ngay để trấn yêu và nhận 20 điểm!" : "Giữ khoảng cách. Khi nút Trấn Yêu đổi màu đỏ, nhấn Space.";
            else if (game.NeedsRescue) hint.text = "Cạn vốn rồi! Mở chợ bằng M để nhận hạt miễn phí nhé.";
            else if (state.harvests == 0) hint.text = "Nhấp cây hoa trắng để hái. Hoặc di chuyển bằng WASD và nhấn E.";
            else if (state.result == SeasonResult.FreePlay) hint.text = "Đơn hàng đã hoàn tất. Tự do chăm vườn hoặc mở Esc để bắt đầu vụ mới.";
            else if (state.StockCount >= 3 && state.expansions > 0) hint.text = "Nhấn M để bán dược liệu. Nhấp vào đơn hàng để xem còn thiếu loại nào.";
            else if (state.StockCount >= 3) hint.text = "Nhấn M để bán dược liệu. Bán đủ ba loại và mở thêm một luống nhé!";
            else if (state.expansions == 0 && state.stones >= 60) hint.text = "Đã đủ 60 linh thạch! Nhấp bảng + 3 ô để mở luống trong chợ.";
            else if (state.Level < 2) hint.text = "Gieo hạt rồi tưới thêm một lần. Đủ 30 tu vi sẽ mở Phong Thuật.";
            else if (state.Level < 3) hint.text = "Nhấn Q để hái mọi cây đã chín. Đủ 100 tu vi sẽ mở Vũ Thuật.";
            else hint.text = "Dùng R để tưới cả vườn và Q để thu hoạch. Nhấn H xem cẩm nang.";
        }

        void RefreshPlot(int i)
        {
            var badge = badges[i];
            var plot = state.plots[i];
            bool growing = plot.Stage == Stage.Growing;
            bool dry = plot.Stage == Stage.Dry;
            badge.bar.gameObject.SetActive(growing);
            badge.symbol.enabled = dry || plot.Stage == Stage.Ripe;
            if (growing)
            {
                Width(badge.fill, 70 * plot.Progress);
                int remaining = Mathf.CeilToInt(Herbs.All[plot.kind].Seconds - plot.elapsed);
                if (remaining != badge.seconds) { badge.seconds = remaining; badge.remaining.text = remaining + "s"; }
            }
            else if (badge.symbol.enabled)
            {
                badge.symbol.sprite = dry ? Art.Item(Icon.Water) : Art.Sparkle;
                badge.symbol.color = dry ? Color.white : Ui.LightGold;
                var center = GardenMap.ToUi(game.map.Center(i));
                badge.symbol.rectTransform.anchoredPosition = new Vector2(center.x + 20, -center.y + 64 + Mathf.Sin(state.played * 4 + i) * 4);
            }
        }

        static void Width(Image image, float width)
        {
            if (Mathf.Abs(image.rectTransform.sizeDelta.x - width) > .025f)
                image.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        }

        public void Toast(string message, float seconds = 2.5f)
        {
            if (message == lastToast && toastTime > .25f) return;
            lastToast = toastLabel.text = message;
            toastTime = seconds;
            toast.gameObject.SetActive(true);
        }

        void Update()
        {
            if (toastTime <= 0) return;
            toastTime -= Time.unscaledDeltaTime;
            if (toastTime <= 0) toast.gameObject.SetActive(false);
        }
    }
}
