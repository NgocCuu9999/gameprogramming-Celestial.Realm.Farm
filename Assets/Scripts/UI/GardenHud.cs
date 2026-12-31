using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // The fixed part of the screen: health, level, order, purse, sky, tools and messages.
    // Every panel belongs to an edge of the window and keeps its distance to it when the window changes its shape.
    public sealed class GardenHud : MonoBehaviour
    {
        sealed class Slot
        {
            public Image bg, icon, chip;
            public Text label, count;
        }

        // A panel that turns glassy while the player or a monster is behind it.
        sealed class Veil
        {
            public CanvasGroup group;
            public RectTransform panel;
        }

        const int ToastSize = 20;
        public RectTransform Modals { get; private set; }
        public WorldLabels Labels { get; private set; }
        GardenController game;
        FarmState state;
        Farm farm;
        RectTransform root, left, top, right, bottom, toast, focus;
        Text journalTitle, journalText, rank, health, exp, power, stones, points, quest, goal, toastLabel, hint, hintTitle, basket, day, sky, strip, spare;
        Meter healthBar, expBar, goalBar;
        Image seasonIcon, skyIcon, spareBadge, curtain, guideFox;
        Minimap minimap;
        readonly Slot[] seeds = new Slot[FarmState.QuickSlots];
        readonly RectTransform[] arrows = new RectTransform[4];
        EffectList effects;
        QuickBar powers;
        readonly List<Veil> veils = new List<Veil>();
        Slot action, wind, rain, sow, ward, heal;
        LevelBanner banner;
        float toastTime, nextDraw, shownHealth, blink, fitted;
        string lastToast = "";

        public void Init(GardenController controller)
        {
            game = controller;
            state = game.State;
            farm = game.Farm;
            root = Ui.Layer("Garden HUD");
            Labels = gameObject.AddComponent<WorldLabels>();
            Labels.Init(game, root);
            for (int i = 0; i < arrows.Length; i++) arrows[i] = Arrow();
            var canvas = root.parent;
            left = Ui.Sheet(canvas, "Top left corner", 0, 1);
            top = Ui.Sheet(canvas, "Top edge", .5f, 1);
            right = Ui.Sheet(canvas, "Top right corner", 1, 1);
            bottom = Ui.Sheet(canvas, "Bottom edge", .5f, 0);
            Profile();
            Sky();
            var journal = Ui.Frame(left, "Journey", 24, 230, 300, 75, false, true);
            Ui.IconImage(journal, Art.SpiritArt(47), 6, 6, 62);
            journalTitle = Ui.Label(journal, "", 72, 6, 215, 31, 18, Ui.LightGold, true);
            journalText = Ui.Label(journal, "", 72, 38, 215, 29, 15, Ui.Pale);
            Ui.Fit(journalTitle, 14);
            Ui.Fit(journalText, 12);
            Ui.Bind(Ui.Image(journal, "Journal", Art.Pill, 0, 0, 300, 75, Color.clear),
                () => game.Journal(state.journey.Trial ? JourneyTab.Realm : state.journey.festival != Festival.None ? JourneyTab.Events : farm.Hero.Waiting ? JourneyTab.Realm : JourneyTab.Story));
            Cover(journal);
            effects = new EffectList(state, left);
            Cover(effects.Panel);
            Order();
            Purse();
            SideButtons();
            Hints(Ui.Sheet(canvas, "Bottom left corner", 0, 0));
            Toolbar();
            minimap = Minimap.Make(game, Ui.Sheet(canvas, "Bottom right corner", 1, 0), 1576 - Minimap.FrameWidth, 602);
            Cover((RectTransform)minimap.transform.parent);
            banner = LevelBanner.Make(top);
            toast = Ui.Frame(top, "Notification", 400, 128, 800, 52, false, true);
            toastLabel = Ui.Center(toast, "", 15, 1, 770, 48, ToastSize, Ui.LightGold, true);
            Ui.Elastic(toast);
            Labels.Panels.Add(toast);
            toast.gameObject.SetActive(false);
            var front = Ui.Sheet(canvas, "Front", .5f, .5f);
            curtain = Ui.Cover(front, "Meditation", Color.clear);
            Modals = Ui.Rect(front, "Dialogs", 0, 0, Ui.Width, Ui.Height);
            shownHealth = state.health;
        }

        void Cover(RectTransform panel)
        {
            veils.Add(new Veil { group = panel.gameObject.AddComponent<CanvasGroup>(), panel = panel });
            Labels.Panels.Add(panel);
        }

        // These two lie between the panels in the corners, so they get shorter in a narrow window.
        void Fit()
        {
            float room = ((RectTransform)root.parent).rect.width;
            if (Mathf.Approximately(room, fitted)) return;
            fitted = room;
            Widen(toast, Mathf.Min(800, room - 868));
            Phrase();
            Widen(focus, Mathf.Min(760, room - 740));
        }

        static void Widen(RectTransform panel, float width)
        {
            panel.sizeDelta = new Vector2(width, panel.sizeDelta.y);
            panel.anchoredPosition = new Vector2((Ui.Width - width) / 2, panel.anchoredPosition.y);
        }

        void Profile()
        {
            var profile = Ui.Frame(left, "Player", 24, 18, 400, 138);
            Ui.Image(profile, "Portrait frame", Art.Circle, 14, 19, 92, 92, Ui.Gold);
            Ui.Image(profile, "Portrait", Art.Circle, 17, 22, 86, 86, Ui.Teal);
            var head = Ui.Image(profile, "Herbalist", Art.Hero(0, 0), 27, 20, 67, 86, Color.white);
            head.preserveAspect = true;
            var name = Ui.Label(profile, game.DisplayName, 120, 8, 262, 28, 21, Ui.Cream, true);
            Ui.Fit(name, 11);
            rank = Ui.Label(profile, "", 120, 35, 262, 22, 15, Ui.LightGold, true);
            healthBar = new Meter(profile, 118, 59, 266, 24, Art.ColorOf("D8453C"), Ui.Deep);
            health = Ui.Center(profile, "", 118, 58, 266, 24, 16, Ui.Cream, true);
            expBar = new Meter(profile, 118, 87, 266, 15, Art.ColorOf("4FC98B"), Ui.Deep);
            exp = Ui.Center(profile, "", 118, 85, 266, 17, 12, Ui.Cream, true);
            Outlined(health);
            Outlined(exp);
            power = Ui.Label(profile, "", 120, 105, 264, 24, 15, Ui.Pale, true);
            Ui.Bind(Ui.Image(profile, "Attributes", Art.Panel, 0, 0, 400, 138, Color.clear), () => game.Show(Window.Stats));
            spareBadge = Ui.Image(profile, "Spare points", Art.Pill, 14, 101, 92, 28, Ui.Gold);
            spare = Ui.Center(spareBadge.transform, "", 0, -1, 92, 28, 15, Ui.Deep, true);
            Cover(profile);
        }

        static void Outlined(Text text)
        {
            var edge = text.gameObject.AddComponent<Outline>();
            edge.effectColor = Ui.Alpha(Ui.Deep, .85f);
            edge.effectDistance = new Vector2(1.2f, -1.2f);
        }

        void Sky()
        {
            var frame = Ui.Frame(left, "Sky", 24, 166, 400, 54, false, true);
            seasonIcon = Ui.IconImage(frame, Art.Symbol(Glyph.Spring), 10, 8, 38);
            day = Ui.Label(frame, "", 54, 2, 190, 49, 16, Ui.Cream, true);
            Ui.Fit(day, 13);
            skyIcon = Ui.IconImage(frame, Art.Symbol(Glyph.Clear), 242, 8, 38);
            sky = Ui.Label(frame, "", 286, 2, 106, 49, 17, Ui.LightGold, true);
            Ui.Fit(sky, 13);
            Ui.Bind(Ui.Image(frame, "Weather", Art.Pill, 0, 0, 400, 54, Color.clear), () => game.Show(Window.Sky));
            Cover(frame);
        }

        void Order()
        {
            var order = Ui.Frame(top, "Quest", 535, 18, 530, 100);
            Ui.IconImage(order, Art.Item(Icon.Scroll), 19, 18, 63);
            quest = Ui.Label(order, "", 98, 9, 412, 36, 21, Ui.LightGold, true);
            goal = Ui.Label(order, "", 98, 43, 412, 30, 17, Ui.Cream);
            Ui.Fit(goal, 13);
            goalBar = new Meter(order, 98, 78, 401, 9, Ui.Gold);
            Ui.Bind(Ui.Image(order, "Objectives", Art.Panel, 0, 0, 530, 100, Color.clear), () => game.Show(Window.Orders));
            Cover(order);
        }

        void Purse()
        {
            var purse = Ui.Frame(right, "Currency", 1176, 18, 232, 98);
            Ui.IconImage(purse, Art.Item(Icon.Stone), 13, 17, 62);
            stones = Ui.Label(purse, "", 84, 10, 136, 42, 27, Ui.LightGold, true);
            points = Ui.Label(purse, "", 84, 51, 136, 32, 17, Ui.Cream);
            Ui.Fit(stones, 15);
            Ui.Fit(points, 12);
            Cover(purse);
            RoundButton("Help", "?", 1424, 24, () => game.Show(Window.Guide));
            RoundButton("Pause", "II", 1505, 24, () => game.Show(Window.Pause));
        }

        void RoundButton(string name, string text, float x, float y, System.Action click)
        {
            var border = Ui.Image(right, "Rim", Art.Circle, x, y, 71, 71, Ui.Gold);
            Ui.Shadow(border, Ui.Alpha(Ui.Deep, .5f));
            Labels.Panels.Add(border.rectTransform);
            var img = Ui.Image(right, name, Art.Circle, x + 3, y + 3, 65, 65, Ui.Dark);
            Ui.Center(img.transform, text, 0, -2, 65, 65, 29, Ui.Cream, true);
            Ui.Bind(img, click);
        }

        void SideButtons()
        {
            SideButton("Herbal", "Dược Phổ", "T", Art.Symbol(Glyph.Book), 128, () => game.Show(Window.Herbal));
            var bag = SideButton("Inventory", "Giỏ đồ", "B", Art.Item(Icon.Basket), 243, () => game.Show(Window.Bag));
            Ui.Image(bag, "Badge", Art.Circle, 66, -9, 38, 38, Ui.Gold);
            basket = Ui.Center(bag, "", 66, -10, 38, 38, 17, Ui.Deep, true);
            Ui.Fit(basket, 11);
            SideButton("Shop", "Chợ", "M", Art.Item(Icon.Market), 358, () => game.Show(Window.Market));
            SideButton("Stats", "Thuộc tính", "C", Art.Symbol(Glyph.Meditate), 473, () => game.Show(Window.Stats));
        }

        Transform SideButton(string id, string title, string key, Sprite icon, int y, System.Action click)
        {
            var side = Ui.Frame(right, id + " frame", 1468, y, 108, 108);
            var hit = Ui.Image(side, id, Art.Panel, 5, 5, 98, 98, Ui.Dark);
            Ui.IconImage(hit.transform, icon, 17, 2, 64);
            Ui.Fit(Ui.Center(hit.transform, title, 2, 64, 94, 30, 17, Ui.Cream, true), 12);
            Ui.Key(hit.transform, key, -12, -6);
            Ui.Bind(hit, click);
            Cover(side);
            return side;
        }

        void Hints(Transform corner)
        {
            var panel = Ui.Frame(corner, "Fox hint", 24, 612, 336, 128);
            guideFox = Ui.IconImage(panel, Art.SpiritArt(0), 10, 5, 53);
            Ui.Bind(Ui.Image(panel, "Meet fox", Art.Pill, 0, 0, 336, 128, Color.clear), () => game.Talk(7));
            hintTitle = Ui.Label(panel, "", 68, 12, 256, 34, 20, Ui.LightGold, true);
            hint = Ui.Label(panel, "", 18, 56, 302, 62, 17, Ui.Pale);
            Ui.Fit(hint, 13);
            Cover(panel);
        }

        void Toolbar()
        {
            focus = Ui.Rect(bottom, "Plant in focus", 420, 722, 760, 36);
            Ui.Box(focus, 0, 0, 760, 34, Ui.Alpha(Ui.Deep, .82f), true);
            strip = Ui.Center(focus, "", 10, -1, 740, 34, 17, Ui.Cream, true);
            Ui.Fit(strip, 12);
            Ui.Elastic(focus);
            Labels.Panels.Add(focus);
            powers = new QuickBar(game, bottom);
            Cover(powers.Panel);
            var tray = Ui.Frame(bottom, "Actions", 128, 766, 1344, 118);
            for (int i = 0; i < seeds.Length; i++)
            {
                int slot = i;
                seeds[i] = MakeSlot(tray, "Seed " + (i + 1), 15 + 97 * i, 92, Art.Item(Icon.Leaf), (i + 1).ToString(), "", () => game.Select(slot));
            }
            action = MakeSlot(tray, "Act", 508, 164, Art.Item(Icon.Sprout), "E", "Gieo hạt", game.ActionAtPlayer);
            wind = MakeSlot(tray, "Wind", 680, 116, Art.Item(Icon.Wind), "Q", "Thu hoạch", game.Wind);
            rain = MakeSlot(tray, "Rain", 801, 116, Art.Item(Icon.Water), "R", "Gọi mưa", game.Rain);
            sow = MakeSlot(tray, "Sow", 922, 116, Art.Item(Icon.Sprout), "G", "Gieo khắp", game.Sow);
            ward = MakeSlot(tray, "Ward", 1043, 158, Art.Symbol(Glyph.Sword), "Space", "Trấn Yêu", game.Ward);
            heal = MakeSlot(tray, "Pill", 1206, 122, Art.Item(Icon.Pill), "F", "Hồi phục", game.Heal);
            heal.chip.enabled = true;
            action.bg.color = Ui.Gold;
            action.label.color = Ui.Deep;
            Cover(tray);
        }

        Slot MakeSlot(RectTransform tray, string id, int x, int width, Sprite sprite, string key, string label, System.Action click)
        {
            var box = Ui.Image(tray, id, Art.Pill, x, 14, width, 90, Ui.Teal);
            var icon = Ui.IconImage(box.transform, sprite, (width - 58) / 2f, 3, 58);
            Ui.Key(box.transform, key, 2, 2, key == "Space" ? 62 : 26);
            var chip = Ui.Box(box.transform, width - 46, 3, 43, 23, Ui.Alpha(Ui.Deep, .82f), true);
            chip.enabled = false;
            var count = Ui.Label(box.transform, "", width - 60, 2, 54, 24, 16, Ui.LightGold, true, TextAnchor.MiddleRight);
            var name = Ui.Center(box.transform, label, 3, 60, width - 6, 27, 16, Ui.Cream, true);
            Ui.Fit(name, 10);
            Ui.Bind(box, click);
            return new Slot { bg = box, icon = icon, chip = chip, label = name, count = count };
        }

        RectTransform Arrow()
        {
            var arrow = Ui.Rect(root, "Monster direction", 0, 0, 54, 54);
            Ui.CenterPivot(arrow);
            Ui.Image(arrow, "Rim", Art.Circle, 0, 0, 54, 54, Ui.Alpha(Ui.Red, .92f));
            var icon = Ui.IconImage(arrow, Art.Symbol(Glyph.Monster), 9, 9, 36);
            icon.color = Ui.Cream;
            arrow.gameObject.SetActive(false);
            return arrow;
        }

        // Called on every frame of play. Text is only rebuilt ten times a second.
        public void Tick(float dt)
        {
            Labels.Refresh();
            Arrows();
            See(dt);
            shownHealth = Mathf.MoveTowards(shownHealth, state.health, farm.Hero.MaxHealth * dt * 1.6f);
            healthBar.Set(shownHealth / farm.Hero.MaxHealth);
            if (Time.time >= nextDraw) Draw();
        }

        public void Refresh()
        {
            if (!root) return;
            Labels.Refresh();
            shownHealth = state.health;
            healthBar.Set(shownHealth / farm.Hero.MaxHealth);
            Draw();
        }

        void Draw()
        {
            nextDraw = Time.time + .1f;
            var hero = farm.Hero;
            rank.text = "Cấp " + state.level + "  ·  " + Cultivator.Title(state.level);
            health.text = Ui.Number(state.health) + " / " + Ui.Number(hero.MaxHealth);
            healthBar.Tint = state.health < hero.MaxHealth * .3f ? Ui.Coral : Art.ColorOf("D8453C");
            expBar.Set(hero.Progress);
            exp.text = hero.AtPeak ? "Viên mãn" : Ui.Number(state.exp) + " / " + Ui.Number(Cultivator.Need(state.level)) + " tu vi";
            power.text = "Công kích " + hero.Attack + "    Phòng ngự " + hero.Defence;
            spareBadge.gameObject.SetActive(state.traitPoints > 0);
            spare.text = "+" + state.traitPoints + " điểm";
            stones.text = Ui.Number(state.stones);
            points.text = Ui.Number(state.score) + " điểm";
            basket.text = state.StockCount < 1000 ? state.StockCount.ToString() : "999+";
            Journey j = state.journey;
            bool happening = j.festival != Festival.None;
            journalTitle.text = j.Trial ? "Y  ·  Đang độ kiếp" : happening ? "I  ·  " + farm.Events.Title : farm.Hero.Waiting ? "Y  ·  Đột phá" : "J  ·  Tiên lộ" + (farm.Chronicle.Complete ? "   •   Có thưởng" : "");
            journalText.text = j.Trial ? "Di chuyển để né sét" : happening ? Herbs.Time(j.eventLeft) + "  ·  Nhấp để xem" : farm.Hero.Waiting ? "Mở thử thách thiên kiếp" :
                j.chapter < Chronicle.StoryCount ? (j.chapter + 1) + ". " + Chronicle.Titles[j.chapter] : "Linh Dược Tông";
            OrderText();
            SkyText();
            for (int i = 0; i < seeds.Length; i++) SeedSlot(i);
            ContextAction();
            Ability(wind, Field.WindLevel, state.windCooldown);
            Ability(rain, Field.RainLevel, state.rainCooldown);
            Ability(sow, Field.SowLevel, state.sowCooldown);
            Ability(ward, 1, 0);
            ward.bg.color = game.Battlefield.InReach ? Ui.Red : Ui.Teal;
            heal.count.text = "×" + state.pills;
            effects.Refresh();
            powers.Refresh();
            strip.text = Focus();
            Hint();
            minimap.Refresh();
        }

        void OrderText()
        {
            var j = state.journey;
            if (j.Trial)
            {
                quest.text = "Thiên kiếp   ·   Đợt " + j.trialRound + " / " + farm.Ascension.Waves;
                goal.text = j.trialHit ? "Chuẩn bị đợt tiếp theo" : "Rời khỏi vòng sét!   " + j.trialTimer.ToString("0.0") + " giây";
                goalBar.Set(j.trialTimer / farm.Ascension.Warning);
                return;
            }
            if (farm.Battle.BossActive)
            {
                var boss = state.foes.Find(v => v.boss != 0);
                quest.text = boss.Name + (boss.enraged ? "   ·   Cuồng nộ" : "");
                goal.text = Ui.Number(boss.health) + " / " + Ui.Number(boss.MaxHealth) + " sinh lực";
                goalBar.Set((float)boss.health / boss.MaxHealth);
                return;
            }
            bool free = state.result == SeasonResult.FreePlay;
            quest.text = free ? "Chăm vườn tự do" : "Đơn hàng thứ " + state.order;
            goal.text = free ? "Kỷ lục " + Ui.Number(state.best) + " điểm  ·  Nhấp để nhận đơn mới" :
                "Bán " + Mathf.Min(state.TotalSold, state.TargetSales) + "/" + state.TargetSales + " cây   ·   " +
                Mathf.Min(state.Varieties, state.TargetKinds) + "/" + state.TargetKinds + " loài   ·   Mở " +
                Mathf.Min(state.expansions, state.TargetBeds) + "/" + state.TargetBeds + " luống";
            goalBar.Set(free ? 1 : (Mathf.Min(1, (float)state.TotalSold / state.TargetSales) + Mathf.Min(1, (float)state.Varieties / state.TargetKinds) +
                Mathf.Min(1, (float)state.expansions / state.TargetBeds)) / 3);
        }

        void SkyText()
        {
            var now = farm.Sky;
            seasonIcon.sprite = Art.Symbol(Glyph.Spring + (int)now.Season);
            day.text = "Mùa " + Herbs.Name(now.Season) + ", ngày " + now.DayOfSeason + "\n" + now.Clock + (now.Night ? ", ban đêm" : ", ban ngày");
            bool trial = state.journey.Trial, moon = now.Night && now.Weather == Weather.Clear;
            skyIcon.sprite = Art.Symbol(trial ? Glyph.Storm : moon ? Glyph.Moon : (Glyph)(int)now.Weather);
            sky.text = trial ? "Thiên kiếp" : moon ? now.DayOfSeason == 2 ? "Trăng tròn" : "Đêm trăng" : Almanac.Name(now.Weather);
        }

        void SeedSlot(int i)
        {
            var slot = seeds[i];
            int kind = state.quick[i];
            bool used = kind >= 0, chosen = used && state.selected == kind;
            slot.bg.color = chosen ? Ui.Mint : used ? Ui.Teal : Ui.Deep;
            slot.icon.enabled = used;
            slot.count.text = used ? "×" + state.seeds[kind] : "";
            slot.label.text = used ? Herbs.Time(Herbs.All[kind].Seconds) : "Trống";
            slot.chip.enabled = used;
            slot.label.color = chosen ? Ui.Deep : Ui.Cream;
            if (!used) return;
            slot.icon.sprite = Art.Crop(kind);
            slot.icon.color = state.seeds[kind] > 0 ? Color.white : Ui.Alpha(Color.white, .4f);
        }

        void Ability(Slot skill, int level, float delay)
        {
            bool locked = state.level < level;
            skill.count.text = locked ? "Cấp " + level : delay > 0 ? Mathf.CeilToInt(delay) + "s" : "";
            skill.count.fontSize = locked ? 14 : 17;
            skill.icon.color = locked || delay > 0 ? Ui.Alpha(Color.white, .42f) : Color.white;
            skill.bg.color = locked || delay > 0 ? Ui.Deep : Ui.Teal;
            skill.label.color = locked ? Ui.Silver : Ui.Cream;
        }

        void ContextAction()
        {
            string text = "Tương tác";
            Sprite icon = Art.Item(Icon.Sprout);
            var place = game.NearStation;
            if (game.AtMeteor) { text = "Nhặt đá"; icon = Art.SpiritArt(35); }
            else if (game.NearbyResident >= 0) { text = game.People.Action(game.NearbyResident); icon = game.People.Face(game.NearbyResident); }
            else if (place)
            {
                text = place.Action;
                icon = StationIcon(place.place);
            }
            else if (game.Nearest >= 0)
                switch (state.plots[game.Nearest].Stage)
                {
                    case Stage.Empty: text = "Gieo hạt"; icon = Art.Crop(state.selected); break;
                    case Stage.Dry: text = "Tưới nước"; icon = Art.Item(Icon.Water); break;
                    case Stage.Ripe: text = "Hái cây"; icon = Art.Item(Icon.Basket); break;
                    default: text = "Đang lớn"; break;
                }
            action.label.text = text;
            action.icon.sprite = icon;
        }

        public static Sprite StationIcon(Place place)
        {
            switch (place)
            {
                case Place.Shop: return Art.Item(Icon.Market);
                case Place.Orders: return Art.Symbol(Glyph.Orders);
                case Place.Sundial: return Art.Symbol(Glyph.Sky);
                case Place.Stele: return Art.Symbol(Glyph.Body);
                case Place.Furnace: return Art.Symbol(Glyph.Cauldron);
                case Place.Spring: return Art.Symbol(Glyph.Fountain);
                case Place.Pavilion: return Art.Symbol(Glyph.Meditate);
                case Place.Dummy: return Art.Symbol(Glyph.Sword);
                default: return Art.Symbol(Glyph.Monster);
            }
        }

        // One line above the tools: the plant under the mouse or at the feet, otherwise the seed in hand.
        string Focus()
        {
            if (powers.Hint != null) return powers.Hint;
            if (game.AtMeteor) return "Thiên thạch  ·  Nhấn E để nhặt quặng";
            if (game.NearbyResident >= 0 && game.Hovered < 0) return game.People.Name(game.NearbyResident) + "  ·  Nhấn E để " + game.People.Action(game.NearbyResident).ToLowerInvariant();
            int i = game.Hovered >= 0 ? game.Hovered : game.Nearest;
            if (state.Unlocked(i) && state.plots[i].kind >= 0)
            {
                var plot = state.plots[i];
                var plant = Herbs.All[plot.kind];
                string text = plant.Name + "  ·  " + (Arrays.Reserved(state, i) ? "Đã khóa Q" : plot.signs != 0 ? "Có thể ra hạt lai" : Herbs.Name(plant.Rank)) + "  ·  ";
                if (plot.Stage == Stage.Dry) return text + "Cần tưới nước";
                if (plot.Stage == Stage.Ripe) return text + "Đã chín, hái được";
                return text + "Còn " + Herbs.Time(farm.Field.Remaining(plot)) + "  ·  Tốc độ lớn " + Mathf.RoundToInt(farm.Field.Rate(plot.kind) * 100) + "%";
            }
            var herb = Herbs.All[state.selected];
            return "Đang cầm hạt " + herb.Name + "  ·  Chín sau " + Herbs.Time(herb.Seconds) + "  ·  " +
                (herb.Season == Season.Any ? "Trồng quanh năm" : "Hợp mùa " + Herbs.Name(herb.Season)) + (herb.Night ? ", lớn về đêm" : "");
        }

        void Hint()
        {
            bool danger = state.HasFoes;
            guideFox.sprite = Art.SpiritArt(Companions.Level(state, Spirit.Fox) == 9 ? 12 : 0);
            hintTitle.color = danger ? Ui.Coral : Ui.LightGold;
            hintTitle.text = danger ? "Yêu quái tới!" : "Bạch Mi";
            if (state.journey.Trial)
            {
                hintTitle.text = "Vượt thiên kiếp";
                hint.text = "Di chuyển ra ngoài vòng sét. Nhấn F khi cần hồi máu.";
                return;
            }
            if (danger)
                hint.text = game.Battlefield.InReach ? "Đã vào tầm kiếm. Giữ Space để trấn yêu!" :
                    state.health < farm.Hero.MaxHealth * .35f ? "Máu còn ít. Nhấn F dùng đan hoặc chạy đến Linh Tuyền phía đông bắc." :
                    "Né vùng đỏ. Giữ Space để trấn yêu. Nhấn V nếu đã lập trận công kích.";
            else if (game.NeedsRescue) hint.text = "Cạn vốn rồi! Mở chợ bằng M để nhận hạt miễn phí nhé.";
            else if (state.harvests == 0) hint.text = "Nhấp cây hoa trắng để hái. Hoặc đi bằng WASD và nhấn E.";
            else if (farm.Chronicle.Complete) hint.text = "Đã xong mục tiêu chương " + (state.journey.chapter + 1) + ". Nhấn J hoặc nhấp vào tớ để nhận thưởng.";
            else if (state.journey.chapter == 1 && state.journey.learnedArrays == 0) hint.text = "Nhấn Z, chọn Hàng 2 và gieo Liệt Hỏa. Tưới cả ba cây nhé!";
            else if (farm.Hero.Waiting) hint.text = "Hãy luyện đan ở lò rồi nhấn Y để độ kiếp.";
            else if (state.traitPoints >= 6) hint.text = "Bạn còn " + state.traitPoints + " điểm thuộc tính. Nhấn C để nâng sức mạnh.";
            else if (state.result == SeasonResult.FreePlay) hint.text = "Tự do chăm vườn. Nhấp vào khung đơn hàng khi muốn nhận đơn mới.";
            else if (state.StockCount >= 4) hint.text = "Giỏ đã có " + state.StockCount + " cây. Nhấn M để bán và tính vào đơn hàng.";
            else if (state.expansions < Beds.Expansions && state.stones >= Beds.Price(state.expansions) * 1.3f)
                hint.text = "Đủ linh thạch mở " + Beds.Name(state.expansions) + " rồi. Nhấp vào biển gỗ trên khoảnh đất đó.";
            else if (state.level < Field.WindLevel) hint.text = "Gieo hạt rồi tưới một lần, cây tự lớn. Lên cấp 2 sẽ có Phong Thuật.";
            else if (state.level < Field.RainLevel) hint.text = "Nhấn Q để hái mọi cây chín. Cấp 3 mở Vũ Thuật tưới cả vườn.";
            else if (state.level < Field.SowLevel) hint.text = "Nhấn T xem Dược Phổ. Loài hiếm chín lâu nhưng cho nhiều tu vi hơn.";
            else hint.text = "Trồng cây đúng mùa lớn nhanh hơn 25%. Nhấn L để xem thiên thời.";
        }

        void See(float dt)
        {
            foreach (var veil in veils)
            {
                // Measured from the middle of the window, which is also the middle of the picture.
                Vector2 corner = root.InverseTransformPoint(veil.panel.position), size = veil.panel.sizeDelta;
                var area = new Rect(corner.x - 30, corner.y - size.y - 70, size.x + 60, size.y + 90);
                bool hidden = Behind(area, game.player.Position);
                foreach (var foe in state.foes) hidden |= Behind(area, new Vector2(foe.x, foe.y));
                veil.group.alpha = Mathf.MoveTowards(veil.group.alpha, hidden ? .38f : 1, dt * 4);
            }
        }

        bool Behind(Rect area, Vector2 world) => area.Contains((world - game.landscape.Center) * 100);

        // Monsters outside the picture are announced at its edge.
        void Arrows()
        {
            int n = 0;
            Vector2 half = game.landscape.HalfView;
            foreach (var foe in state.foes)
            {
                var at = new Vector2(foe.x, foe.y);
                if (n == arrows.Length || game.landscape.Sees(at, -.2f)) continue;
                var way = at - game.landscape.Center;
                way *= Mathf.Min((half.x - .55f) / Mathf.Max(.01f, Mathf.Abs(way.x)), (half.y - 1.75f) / Mathf.Max(.01f, Mathf.Abs(way.y)));
                var arrow = arrows[n++];
                arrow.gameObject.SetActive(true);
                arrow.anchoredPosition = new Vector2(800 + way.x * 100, -450 + way.y * 100);
                arrow.localScale = Vector3.one * (1 + .08f * Mathf.Sin(state.played * 6));
            }
            for (; n < arrows.Length; n++) arrows[n].gameObject.SetActive(false);
        }

        public void LevelUp(int level, int count) => banner.Show(level, count, state);
        public void Blink() => blink = 1;

        public void Toast(string message, float seconds = 2.5f)
        {
            if (message == lastToast && toastTime > .25f) return;
            lastToast = message;
            Phrase();
            toastTime = seconds;
            toast.gameObject.SetActive(true);
        }

        // The spoils of a strong monster do not fit in one line. The frame grows with the second one,
        // and in a narrow window the letters get smaller, so that a line is never broken again.
        void Phrase()
        {
            float room = toastLabel.rectTransform.rect.width, longest = 1;
            toastLabel.fontSize = ToastSize;
            bool two = Ui.Length(toastLabel, lastToast) > room;
            string text = two ? Ui.Halves(lastToast) : lastToast;
            foreach (string line in text.Split('\n')) longest = Mathf.Max(longest, Ui.Length(toastLabel, line));
            toastLabel.fontSize = Mathf.Clamp(Mathf.FloorToInt(ToastSize * (room - 6) / longest), 13, ToastSize);
            toastLabel.text = text;
            toast.sizeDelta = new Vector2(toast.sizeDelta.x, two ? 76 : 52);
        }

        // Dialogs show their own notice line. A leftover toast would cover their title and close button.
        public void HideToast()
        {
            toastTime = 0;
            toast.gameObject.SetActive(false);
            banner.Hide();
        }

        void Update()
        {
            Fit();
            if (blink > 0)
            {
                blink = Mathf.Max(0, blink - Time.deltaTime * .9f);
                curtain.color = Ui.Alpha(Ui.Deep, Mathf.Sin(blink * Mathf.PI) * .96f);
            }
            if (toastTime <= 0) return;
            toastTime -= Time.deltaTime;
            if (toastTime <= 0) toast.gameObject.SetActive(false);
        }
    }
}
