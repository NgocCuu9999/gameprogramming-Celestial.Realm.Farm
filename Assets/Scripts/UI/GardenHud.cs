using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Only the portrait, sky, purse and frequently used tools stay on screen.
    public sealed partial class GardenHud : MonoBehaviour
    {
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
        RectTransform root, profile, sky, purse, gems, hide, pause, alert, toast, focus, mapPanel, drawer;
        Text rank, title, health, stones, crystals, clock, headline, detail, toastLabel, strip;
        Meter healthBar, expBar, alertBar;
        Image skyIcon, spare, curtain, alertIcon;
        Minimap minimap;
        readonly RectTransform[] arrows = new RectTransform[6];
        EffectList effects;
        QuickBar powers;
        GardenToolbar toolbar;
        GardenMenu menu;
        readonly List<Veil> veils = new List<Veil>();
        LevelBanner banner;
        float toastTime, nextDraw, shownHealth, blink, fitted;
        string lastToast = "";
        System.Action behind;

        public void Init(GardenController controller)
        {
            game = controller;
            state = game.State;
            farm = game.Farm;
            root = Ui.Layer("Garden HUD");
            var canvas = root.parent;
            visibility = canvas.gameObject.AddComponent<CanvasGroup>();
            Labels = gameObject.AddComponent<WorldLabels>();
            Labels.Init(game, root);
            for (int i = 0; i < arrows.Length; i++) arrows[i] = Arrow();

            var left = Ui.Sheet(canvas, "Top left corner", 0, 1);
            var top = Ui.Sheet(canvas, "Top edge", .5f, 1);
            var right = Ui.Sheet(canvas, "Top right corner", 1, 1);
            var bottomLeft = Ui.Sheet(canvas, "Bottom left corner", 0, 0);
            var bottom = Ui.Sheet(canvas, "Bottom edge", .5f, 0);
            var bottomRight = Ui.Sheet(canvas, "Bottom right corner", 1, 0);
            Profile(left);
            effects = new EffectList(state, left);
            Cover(effects.Panel);
            Status(right);
            Alerts(top);
            toolbar = new GardenToolbar(game, bottomLeft, bottom, bottomRight, TogglePowers, ToggleMenu);
            Cover(toolbar.Seeds);
            Cover(toolbar.Actions);
            Cover(toolbar.Shortcuts);
            powers = new QuickBar(game, bottom);
            Labels.Panels.Add(powers.Panel);
            menu = new GardenMenu(game, bottomRight, CloseDrawer, ToggleMap);
            Labels.Panels.Add(menu.Panel);
            Map(bottomRight);

            focus = Ui.Rect(bottom, "Plant in focus", 420, 750, 760, 36);
            Ui.Box(focus, 0, 0, 760, 36, Ui.Alpha(Ui.Deep, .93f), true);
            strip = Ui.Center(focus, "", 12, -1, 736, 36, 17, Ui.Cream, true);
            Ui.Fit(strip, 12);
            Ui.Elastic(focus);
            Labels.Panels.Add(focus);
            focus.gameObject.SetActive(false);

            var front = Ui.Sheet(canvas, "Front", .5f, .5f);
            curtain = Ui.Cover(front, "Meditation", Color.clear);
            Modals = Ui.Rect(front, "Dialogs", 0, 0, Ui.Width, Ui.Height);
            shownHealth = state.health;
            pointer = Controls.Pointer;
            autoHide = PlayerPrefs.GetInt(AutoKey, 1) != 0;
            if (state.harvests == 0 && state.plots[8].Stage == Stage.Ripe)
                Toast("Nhấp vào hoa trắng để hái  ·  Nhấn Tab để xem các chức năng", 6);
        }

        void Cover(RectTransform panel)
        {
            veils.Add(new Veil { group = panel.gameObject.AddComponent<CanvasGroup>(), panel = panel });
            Labels.Panels.Add(panel);
        }

        void Fit()
        {
            float room = ((RectTransform)root.parent).rect.width;
            if (Mathf.Approximately(room, fitted)) return;
            fitted = room;
            toolbar.Align(room);
            Phrase();
        }

        static void Widen(RectTransform panel, float width)
        {
            panel.sizeDelta = new Vector2(width, panel.sizeDelta.y);
            panel.anchoredPosition = new Vector2((Ui.Width - width) / 2, panel.anchoredPosition.y);
        }

        void Profile(Transform left)
        {
            profile = Ui.Frame(left, "Player", 24, 18, 286, 106);
            Ui.Image(profile, "Portrait frame", Art.Circle, 10, 21, 64, 64, Ui.Gold);
            Ui.Image(profile, "Portrait", Art.Circle, 12, 23, 60, 60, Ui.Teal);
            var head = Ui.Image(profile, "Herbalist", Art.Hero(0, 0), 18, 21, 48, 61, Color.white);
            head.preserveAspect = true;
            string shortName = game.DisplayName;
            var name = Ui.Label(profile, shortName, 82, 6, 113, 28, 18, Ui.Cream, true);
            while (shortName.Length > 1 && Ui.Length(name, name.text) > 113 * 18f / 12)
            {
                shortName = shortName.Substring(0, shortName.Length - 1);
                name.text = shortName + "…";
            }
            Ui.Fit(name, 11);
            rank = Ui.Label(profile, "", 196, 6, 75, 28, 16, Ui.Mint, true, TextAnchor.MiddleRight);
            title = Ui.Label(profile, "", 82, 31, 189, 24, 17, Ui.LightGold, true);
            Ui.Fit(title, 12);
            healthBar = new Meter(profile, 82, 58, 189, 21, Art.ColorOf("D8453C"), Ui.Deep);
            health = Ui.Center(profile, "", 82, 57, 189, 21, 15, Ui.Cream, true);
            var edge = health.gameObject.AddComponent<Outline>();
            edge.effectColor = Ui.Alpha(Ui.Deep, .85f);
            edge.effectDistance = new Vector2(1, -1);
            expBar = new Meter(profile, 82, 85, 189, 8, Ui.Mint, Ui.Alpha(Ui.Pale, .22f));
            spare = Ui.Image(profile, "Spare points", Art.Circle, 52, 63, 24, 24, Ui.Gold);
            Ui.Center(spare.transform, "+", 0, -2, 24, 24, 20, Ui.Deep, true);
            Ui.Bind(Ui.Image(profile, "Attributes", Art.Panel, 0, 0, 286, 106, Color.clear), () => game.Show(Window.Stats));
            Cover(profile);
        }

        void Status(Transform right)
        {
            sky = Ui.Frame(right, "Sky", 1198, 18, 116, 54, false, true);
            skyIcon = Ui.IconImage(sky, Art.Symbol(Glyph.Clear), 8, 8, 38);
            clock = Ui.Center(sky, "", 46, 0, 61, 52, 18, Ui.Cream, true);
            Ui.Bind(Ui.Image(sky, "Weather", Art.Pill, 0, 0, 116, 54, Color.clear), () => game.Show(Window.Sky));
            Cover(sky);
            purse = Ui.Frame(right, "Currency", 1322, 18, 130, 54, false, true);
            Ui.Elastic(purse);
            Ui.IconImage(purse, Art.Item(Icon.Stone), 8, 8, 38);
            stones = Ui.Label(purse, "", 47, 1, 74, 50, 20, Ui.LightGold, true);
            Ui.Fit(stones, 13);
            // The second currency only appears when there is a way to earn it.
            gems = Ui.Rect(purse, "Spirit crystals", 0, 46, 130, 40);
            Ui.IconImage(gems, Art.SpiritArt(48), 10, 1, 34);
            crystals = Ui.Label(gems, "", 47, 0, 74, 36, 20, Ui.Mint, true);
            Ui.Fit(crystals, 13);
            Cover(purse);
            hide = Circle(right, "Hide interface", 1460, () => SetView(ViewMode.Manual));
            Ui.IconImage(hide, Art.Eye, 8, 8, 34).color = Ui.Cream;
            pause = Circle(right, "Pause", 1522, () => game.Show(Window.Pause));
            Ui.Image(pause, "Left bar", null, 15, 14, 7, 22, Ui.Cream);
            Ui.Image(pause, "Right bar", null, 28, 14, 7, 22, Ui.Cream);
        }

        RectTransform Circle(Transform parent, string name, float x, System.Action click)
        {
            var rim = Ui.Image(parent, name + " rim", Art.Circle, x, 18, 54, 54, Ui.Gold);
            Ui.Shadow(rim, Ui.Alpha(Ui.Deep, .6f));
            Labels.Panels.Add(rim.rectTransform);
            var button = Ui.Image(parent, name, Art.Circle, x + 2, 20, 50, 50, Ui.Dark);
            Ui.Bind(button, click);
            return button.rectTransform;
        }

        void Alerts(Transform top)
        {
            alert = Ui.Frame(top, "Warning", 589, 18, 422, 76, false, true);
            alertIcon = Ui.IconImage(alert, Art.Symbol(Glyph.Storm), 10, 10, 54);
            headline = Ui.Label(alert, "", 72, 4, 332, 28, 20, Ui.LightGold, true);
            Ui.Fit(headline, 14);
            detail = Ui.Label(alert, "", 72, 31, 332, 25, 16, Ui.Cream);
            Ui.Fit(detail, 12);
            alertBar = new Meter(alert, 72, 59, 332, 7, Ui.Gold);
            Ui.Bind(Ui.Image(alert, "Event", Art.Pill, 0, 0, 422, 76, Color.clear), () =>
                game.Journal(state.journey.Trial ? JourneyTab.Realm : JourneyTab.Events));
            Cover(alert);
            banner = LevelBanner.Make(top);
            Labels.Panels.Add(banner.Panel);
            toast = Ui.Frame(top, "Notification", 400, 18, 800, 52, false, true);
            toastLabel = Ui.Center(toast, "", 15, 1, 770, 48, ToastSize, Ui.LightGold, true);
            Ui.Elastic(toast);
            Labels.Panels.Add(toast);
            toast.Find("Rim").GetComponent<Image>().raycastTarget = false;
            toast.gameObject.SetActive(false);
        }

        void Map(Transform right)
        {
            float w = Minimap.FrameWidth;
            mapPanel = Ui.Rect(right, "Map panel", 1576 - w, 782 - Minimap.FrameHeight - 43, w, Minimap.FrameHeight + 43);
            Ui.Image(mapPanel, "Map title", Art.Pill, 0, 0, w, 46, Ui.Dark, true);
            Ui.Label(mapPanel, "Bản đồ  ·  F2", 14, 1, 170, 38, 17, Ui.Cream, true);
            Ui.Button(mapPanel, "Close map", "×", w - 41, 4, 36, 32, CloseDrawer, Ui.Teal, Ui.Cream, 24);
            minimap = Minimap.Make(game, mapPanel, 0, 41);
            Labels.Panels.Add(mapPanel);
            mapPanel.gameObject.SetActive(false);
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

        // Text updates at ten frames a second. Bars and labels follow the moving world every frame.
        public void Tick(float dt)
        {
            if (Hidden) return;
            Labels.Refresh();
            Arrows();
            See(dt);
            shownHealth = Mathf.MoveTowards(shownHealth, state.health, farm.Hero.MaxHealth * dt * 1.6f);
            healthBar.Set(shownHealth / farm.Hero.MaxHealth);
            if (Time.time >= nextDraw) Draw();
        }

        public void Refresh()
        {
            if (!root || Hidden) return;
            Labels.Refresh();
            shownHealth = state.health;
            healthBar.Set(shownHealth / farm.Hero.MaxHealth);
            Draw();
        }

        void Draw()
        {
            nextDraw = Time.time + .1f;
            var hero = farm.Hero;
            rank.text = "Cấp " + state.level;
            title.text = Cultivator.Title(state.level);
            health.text = Ui.Number(state.health) + " / " + Ui.Number(hero.MaxHealth);
            healthBar.Tint = state.health < hero.MaxHealth * .3f ? Ui.Coral : Art.ColorOf("D8453C");
            expBar.Set(hero.Progress);
            spare.gameObject.SetActive(state.traitPoints > 0);
            stones.text = Ui.Number(state.stones);
            crystals.text = Ui.Number(state.journey.crystals);
            bool rich = state.Peak >= Raid.From || state.journey.crystals > 0;
            if (gems.gameObject.activeSelf != rich) gems.gameObject.SetActive(rich);
            purse.sizeDelta = new Vector2(130, rich ? 90 : 54);
            var now = farm.Sky;
            clock.text = now.Clock;
            skyIcon.sprite = Art.Symbol(state.journey.Trial ? Glyph.Storm : now.Night && now.Weather == Weather.Clear ? Glyph.Moon : (Glyph)now.Weather);
            Warning();
            effects.Refresh();
            bool available = powers.Available;
            if (drawer == powers.Panel && !available) SetDrawer(null);
            powers.Refresh();
            toolbar.Refresh(((RectTransform)root.parent).rect.width, available, drawer == powers.Panel, drawer == menu.Panel);
            if (drawer == mapPanel) minimap.Refresh();
            menu.Refresh();
            Context();
        }

        void Warning()
        {
            var j = state.journey;
            var boss = state.foes.Find(v => v.boss != 0);
            bool raid = j.raid != RaidPhase.None;
            bool active = j.Trial || boss != null || raid || j.festival != Festival.None;
            if (alert.gameObject.activeSelf != active) alert.gameObject.SetActive(active);
            StackNotices();
            if (!active) return;
            if (j.Trial)
            {
                bool now = farm.Tribulation.Closing;
                alertIcon.sprite = Art.Symbol(Glyph.Storm);
                headline.text = "Lôi kiếp   ·   Tia sét " + j.trialRound + " / " + farm.Tribulation.Bolts;
                detail.text = j.trialHit ? "Nhấn F nếu cần hồi máu trước tia kế tiếp" : j.guard > 0 ? "Khiên đã giơ, đứng vững!" :
                    j.guardWait > 0 ? "Giơ khiên quá sớm, đang lấy lại sức" : now ? "Đỡ ngay!  Nhấn Space" : "Chờ vòng sáng khép tới bệ đá";
                alertBar.Set(j.trialHit ? 0 : j.trialTimer / farm.Tribulation.Charge);
                alertBar.Tint = now ? Ui.Coral : Ui.Gold;
            }
            else if (boss != null)
            {
                alertIcon.sprite = Art.SpiritArt(23 + boss.boss);
                headline.text = boss.Name + "  ·  Cấp " + boss.level + (boss.enraged ? "  ·  Cuồng nộ" : "");
                detail.text = Ui.Number(boss.health) + " / " + Ui.Number(boss.MaxHealth) + " sinh lực";
                alertBar.Set((float)boss.health / boss.MaxHealth);
                alertBar.Tint = Ui.Gold;
            }
            else if (raid)
            {
                int left = farm.Raid.Standing;
                string time = Herbs.Time(j.raidLeft);
                bool fury = j.raid == RaidPhase.Fury;
                alertIcon.sprite = Art.Symbol(Glyph.Monster);
                headline.text = j.raid == RaidPhase.Warning ? "Đại yêu sắp tới!" : (fury ? "Đại yêu cuồng nộ" : "Đại yêu tấn công") + "  ·  Còn " + left + " con";
                detail.text = j.raid == RaidPhase.Warning ? "Tới sau " + time + "  ·  Bạn nên hồi đầy máu trước" :
                    fury ? "Bỏ đi sau " + time + "  ·  Đòn đánh mạnh hơn 35%" : "Phá vườn sau " + time + "  ·  Hãy hạ hết trước lúc đó";
                alertBar.Set(j.raidLeft / Raid.Length(j.raid));
                alertBar.Tint = fury || j.raidLeft < 20 ? Ui.Coral : Ui.Gold;
            }
            else
            {
                alertIcon.sprite = Art.SpiritArt(35);
                headline.text = farm.Events.Title;
                detail.text = "Còn " + Herbs.Time(j.eventLeft) + "  ·  Nhấn I để xem";
                alertBar.Set(j.eventLeft / Phenomena.Duration(j.festival));
                alertBar.Tint = Ui.Gold;
            }
        }

        // Leave the centre of the garden free, including when a harvest earns a level and a rare seed.
        void StackNotices()
        {
            float top = alert.gameObject.activeSelf ? 104 : 18;
            if (banner.isActiveAndEnabled)
            {
                var panel = banner.Panel;
                panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, -top);
                top += panel.sizeDelta.y + 8;
            }
            // Above the altar the storm has its eye up there, and the abyss below the terrace has room for words.
            if (game.Away) top = ((RectTransform)root.parent).rect.height - Ui.Height + 664;
            toast.anchoredPosition = new Vector2(toast.anchoredPosition.x, -top);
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
                case Place.Altar: return Art.Symbol(Glyph.Essence);
                case Place.Gate: case Place.Dais: return Art.Symbol(Glyph.Storm);
                case Place.Return: return Art.Item(Icon.Sprout);
                default: return Art.Symbol(Glyph.Monster);
            }
        }

        // One description at a time, only while inspecting a tool or a plot.
        void Context()
        {
            string text = game.Paused || drawer == menu.Panel ? null : Focus();
            if (focus.gameObject.activeSelf != (text != null)) focus.gameObject.SetActive(text != null);
            if (text == null) return;
            // A lower row can reach the toolbelt. Give its meter room by using the free top edge.
            Rect canvas = ((RectTransform)root.parent).rect;
            int plot = game.FocusedPlot;
            bool low = state.Unlocked(plot) && canvas.height * .5f +
                (game.map.Center(plot).y - game.landscape.Center.y) * 100 < (drawer == powers.Panel ? 322 : 220);
            float y = drawer == powers.Panel ? -648 : -750;
            if (low)
            {
                float top = -toast.anchoredPosition.y + (toast.gameObject.activeSelf ? toast.sizeDelta.y + 8 : 0);
                y = canvas.height - Ui.Height - top;
            }
            if (text != strip.text || !Mathf.Approximately(focus.anchoredPosition.y, y))
            {
                strip.text = text;
                Widen(focus, Mathf.Min(low ? canvas.width - 832 : 784, Mathf.Ceil(Ui.Length(strip, text)) + 32));
                focus.anchoredPosition = new Vector2(focus.anchoredPosition.x, y);
            }
        }

        static bool Over(RectTransform panel) => RectTransformUtility.RectangleContainsScreenPoint(panel, Controls.Pointer);

        string Focus()
        {
            if (Over(hide)) return "Ẩn giao diện  ·  Nhấn F9 hoặc nhấp chuột để hiện lại";
            if (Over(pause)) return "Esc  ·  Tạm dừng và cài đặt";
            if (Over(profile))
            {
                var exp = farm.Hero.AtPeak ? "Đã tới đỉnh" : farm.Hero.Waiting ? "Đầy tu vi, chờ độ kiếp" :
                    Ui.Number(state.exp) + " / " + Ui.Number(Cultivator.Need(state.level)) + " tu vi";
                return game.DisplayName + "  ·  " + Cultivator.Title(state.level) + "  ·  " + exp + "  ·  C  ·  Thuộc tính" +
                    (state.traitPoints > 0 ? "  (+" + state.traitPoints + " điểm)" : "");
            }
            if (Over(purse)) return Ui.Number(state.stones) + " nguyên thạch  ·  " + (gems.gameObject.activeSelf ? Ui.Number(state.journey.crystals) + " linh tinh  ·  " : "") + Ui.Number(state.score) + " điểm  ·  Kỷ lục " + Ui.Number(state.best);
            if (Over(sky))
            {
                var now = farm.Sky;
                return "Mùa " + Herbs.Name(now.Season) + ", ngày " + now.DayOfSeason + "  ·  " + Almanac.Name(now.Weather) + "  ·  L xem thiên thời";
            }
            if (effects.Hint != null) return effects.Hint;
            if (powers.Hint != null) return powers.Hint;
            string tool = toolbar.Hint();
            if (tool != null) return tool;
            int i = game.FocusedPlot;
            if (!state.Unlocked(i)) return null;
            var plot = state.plots[i];
            if (plot.broken) return "Đất bị đại yêu phá  ·  Nhấn E để sửa  ·  " + Ui.Number(Raid.PlotPrice(state)) + " nguyên thạch";
            if (plot.kind < 0) return GardenToolbar.SeedInfo(state.selected);
            var plant = Herbs.All[plot.kind];
            string text = plant.Name + "  ·  " + (Arrays.Reserved(state, i) ? "Đã khóa Q" : plot.signs != 0 ? "Có thể ra hạt lai" : Herbs.Name(plant.Rank)) + "  ·  ";
            if (plot.Stage == Stage.Dry) return text + "Cần tưới nước";
            if (plot.Stage == Stage.Ripe) return text + "Đã chín, hái được";
            return text + "Còn " + Herbs.Time(farm.Field.Remaining(plot)) + "  ·  Tốc độ " + Mathf.RoundToInt(farm.Field.Rate(plot.kind) * 100) + "%";
        }

        void See(float dt)
        {
            foreach (var veil in veils)
            {
                if (!veil.panel.gameObject.activeSelf) continue;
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

        public void LevelUp(int level, int count, int fresh)
        {
            if (Hidden) return;
            banner.Show(level, count, fresh);
            StackNotices();
        }

        // The picture goes dark for a moment. What nobody should see happens in the middle of it.
        public void Blink(System.Action change = null)
        {
            if (Hidden) SetView(ViewMode.Playing);
            SetDrawer(null);
            behind = change;
            blink = 1;
        }

        public void Toast(string message, float seconds = 2.5f)
        {
            if (Hidden || message == lastToast && toastTime > .25f) return;
            lastToast = message;
            Phrase();
            toastTime = seconds;
            toast.gameObject.SetActive(true);
        }

        // The spoils of a strong monster do not fit in one line. The frame grows with the second one,
        // and in a narrow window the letters get smaller, so that a line is never broken again.
        void Phrase()
        {
            toastLabel.fontSize = ToastSize;
            float maxWidth = Mathf.Min(800, ((RectTransform)root.parent).rect.width - 832);
            float width = Mathf.Clamp(Mathf.Ceil(Ui.Length(toastLabel, lastToast)) + 40, 200, maxWidth);
            Widen(toast, width);
            float room = width - 30, longest = 1;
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
            FadeView();
            if (!visibility.gameObject.activeSelf) return;
            Fit();
            if (blink > 0)
            {
                blink = Mathf.Max(0, blink - Time.deltaTime * .9f);
                curtain.color = Ui.Alpha(Ui.Deep, Mathf.Min(1, Mathf.Sin(blink * Mathf.PI) * 1.15f));
                if (blink <= .5f && behind != null)
                {
                    var change = behind;
                    behind = null;
                    change();
                }
            }
            if (toastTime <= 0) return;
            toastTime -= Time.deltaTime;
            if (toastTime <= 0) toast.gameObject.SetActive(false);
        }
    }
}
