using System;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // The icon, caption and key share one target, including the space between them.
    sealed class HudButton
    {
        public readonly Image Plate, Icon;
        public readonly Text Caption;
        public RectTransform Rect => Plate.rectTransform;
        public bool Hovered => Rect.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(Rect, Controls.Pointer);

        public HudButton(Transform parent, string id, float x, float y, float width, Sprite sprite, string key, string text, Action click)
        {
            Plate = Ui.Image(parent, id, Art.Pill, x, y, width, 72, Ui.Teal);
            Icon = Ui.IconImage(Rect, sprite, (width - 46) / 2, 1, 46);
            Caption = Ui.Center(Rect, text, 3, 46, width - 6, 24, 16, Ui.Cream, true);
            Ui.Fit(Caption, 12);
            if (key.Length > 0)
            {
                float w = key.Length == 1 ? 19 : key.Length * 8 + 8;
                Ui.Box(Rect, 0, 0, w, 19, Ui.Alpha(Ui.Deep, .95f), true);
                Ui.Center(Rect, key, 0, -1, w, 19, 13, Ui.Cream, true);
            }
            Ui.Bind(Plate, click);
        }

        public void Tint(Color fill, Color ink)
        {
            Plate.color = fill;
            Caption.color = ink;
        }

        public Text Badge()
        {
            float x = Rect.sizeDelta.x - 34;
            var backing = Ui.Image(Rect, "Badge", Art.Pill, x, -2, 38, 22, Ui.Gold);
            var label = Ui.Center(backing.transform, "", 1, -1, 36, 22, 14, Ui.Ink, true);
            Ui.Fit(label, 11);
            return label;
        }
    }

    // The three groups are anchored separately. Only occupied seed slots and learned actions take space.
    sealed class GardenToolbar
    {
        readonly GardenController game;
        FarmState S => game.State;
        readonly HudButton[] seeds = new HudButton[FarmState.QuickSlots];
        readonly HudButton action, wind, rain, sow, ward, heal, spells, bag, more;
        readonly Text basket, pills;
        readonly Image reward;
        public RectTransform Seeds { get; }
        public RectTransform Actions { get; }
        public RectTransform Shortcuts { get; }

        public GardenToolbar(GardenController game, Transform left, Transform middle, Transform right, Action togglePowers, Action toggleMenu)
        {
            this.game = game;
            Seeds = Tray(left, "Seeds", 24, 370);
            for (int i = 0; i < seeds.Length; i++)
            {
                int slot = i;
                seeds[i] = new HudButton(Seeds, "Seed " + (i + 1), 0, 8, 65, Art.Item(Icon.Leaf), (i + 1).ToString(), "", () => game.Select(slot));
            }
            Actions = Tray(middle, "Actions", 0, 668);
            action = Tool("Act", 120, Art.Item(Icon.Sprout), "E", "Tương tác", game.ActionAtPlayer);
            action.Tint(Ui.Gold, Ui.Ink);
            wind = Tool("Wind", 86, Art.Item(Icon.Wind), "Q", "Thu hái", game.Wind);
            rain = Tool("Rain", 86, Art.Item(Icon.Water), "R", "Gọi mưa", game.Rain);
            sow = Tool("Sow", 90, Art.Item(Icon.Sprout), "G", "Gieo khắp", game.Sow);
            ward = Tool("Ward", 90, Art.Symbol(Glyph.Sword), "Space", "Trấn yêu", game.Ward);
            heal = Tool("Pill", 80, Art.Item(Icon.Pill), "F", "Hồi máu", game.Heal);
            pills = heal.Badge();
            spells = Tool("Spells", 76, Art.Symbol(Glyph.Star), "P", "Phép", togglePowers);
            Shortcuts = Tray(right, "Shortcuts", 1310, 266);
            bag = new HudButton(Shortcuts, "Inventory", 8, 8, 80, Art.Item(Icon.Basket), "B", "Giỏ đồ", () => game.Show(Window.Bag));
            basket = bag.Badge();
            new HudButton(Shortcuts, "Shop", 93, 8, 76, Art.Item(Icon.Market), "M", "Chợ", () => game.Show(Window.Market));
            more = new HudButton(Shortcuts, "More", 174, 8, 84, Art.Menu, "Tab", "Thêm", toggleMenu);
            more.Icon.rectTransform.sizeDelta = Vector2.one * 34;
            more.Icon.rectTransform.anchoredPosition = new Vector2(25, -9);
            reward = Ui.Image(more.Rect, "News", Art.Circle, 68, 4, 12, 12, Ui.Gold);
        }

        static RectTransform Tray(Transform edge, string name, float x, float width)
        {
            var panel = Ui.Frame(edge, name, x, 796, width, 88, false, true);
            Ui.Elastic(panel);
            return panel;
        }

        HudButton Tool(string id, float width, Sprite icon, string key, string title, Action click) =>
            new HudButton(Actions, id, 0, 8, width, icon, key, title, click);

        // Width varies with progression. Keep the primary action away from both corner groups even at 1400 units.
        public void Align(float width)
        {
            float w = Actions.sizeDelta.x, seeds = Seeds.gameObject.activeSelf ? Seeds.sizeDelta.x + 14 : 0;
            float start = Mathf.Max((width - w) / 2, 24 + seeds);
            Actions.anchoredPosition = new Vector2((Ui.Width - width) / 2 + start, -796);
        }

        static float Place(HudButton item, float x, bool show = true)
        {
            if (item.Rect.gameObject.activeSelf != show) item.Rect.gameObject.SetActive(show);
            if (!show) return x;
            item.Rect.anchoredPosition = new Vector2(x, -8);
            return x + item.Rect.sizeDelta.x + 5;
        }

        public void Refresh(float width, bool hasPowers, bool expanded, bool menu)
        {
            float x = 8;
            for (int i = 0; i < seeds.Length; i++)
            {
                int kind = S.quick[i];
                var seed = seeds[i];
                x = Place(seed, x, kind >= 0);
                if (kind < 0) continue;
                bool chosen = kind == S.selected;
                seed.Tint(chosen ? Ui.Mint : Ui.Teal, chosen ? Ui.Deep : Ui.Cream);
                seed.Icon.sprite = Art.Crop(kind);
                seed.Icon.color = S.seeds[kind] > 0 ? Color.white : Ui.Alpha(Color.white, .4f);
                seed.Caption.text = "×" + Ui.Number(S.seeds[kind]);
            }
            Seeds.sizeDelta = new Vector2(x + 3, 88);
            // Beyond the gate there is nothing to sow or to water, and during the trial nothing to walk up to.
            bool away = game.Away;
            if (Seeds.gameObject.activeSelf == away) Seeds.gameObject.SetActive(!away);
            ContextAction();
            x = Place(action, 8, !S.journey.Trial);
            x = Ability(wind, x, Field.WindLevel, S.windCooldown, "Thu hái");
            x = Ability(rain, x, Field.RainLevel, S.rainCooldown, "Gọi mưa");
            x = Ability(sow, x, Field.SowLevel, S.sowCooldown, "Gieo khắp");
            x = Place(ward, x);
            x = Place(heal, x);
            x = Place(spells, x, hasPowers);
            Actions.sizeDelta = new Vector2(x + 3, 88);
            Align(width);
            Defence(away);
            spells.Tint(expanded ? Ui.Mint : Ui.Teal, expanded ? Ui.Deep : Ui.Cream);
            pills.text = Ui.Number(S.pills);
            heal.Icon.color = S.pills > 0 ? Color.white : Ui.Alpha(Color.white, .45f);
            int stock = S.StockCount;
            basket.transform.parent.gameObject.SetActive(stock > 0);
            basket.text = stock < 1000 ? stock.ToString() : "999+";
            more.Tint(menu ? Ui.Gold : Ui.Teal, menu ? Ui.Ink : Ui.Cream);
            more.Icon.color = menu ? Ui.Ink : Ui.LightGold;
            reward.enabled = !menu && (game.Farm.Chronicle.Complete || game.Farm.Hero.Waiting);
        }

        // One key for both: the sword against monsters, the guard against the lightning.
        void Defence(bool away)
        {
            var j = S.journey;
            ward.Icon.sprite = Art.Symbol(away ? Glyph.Guard : Glyph.Sword);
            ward.Caption.text = away ? "Đỡ sét" : "Trấn yêu";
            if (!away) { ward.Tint(game.Battlefield.InReach ? Ui.Red : Ui.Teal, Ui.Cream); return; }
            bool now = game.Farm.Tribulation.Closing && j.guardWait <= 0;
            ward.Tint(now ? Ui.Gold : j.guard > 0 ? Ui.Jade : j.guardWait > 0 ? Ui.Deep : Ui.Teal, now ? Ui.Ink : Ui.Cream);
        }

        float Ability(HudButton slot, float x, int level, float delay, string title)
        {
            if (S.level < level || game.Away) return Place(slot, x, false);
            slot.Caption.text = delay > 0 ? Mathf.CeilToInt(delay) + "s" : title;
            slot.Icon.color = delay > 0 ? Ui.Alpha(Color.white, .45f) : Color.white;
            slot.Tint(delay > 0 ? Ui.Deep : Ui.Teal, delay > 0 ? Ui.LightGold : Ui.Cream);
            return Place(slot, x);
        }

        void ContextAction()
        {
            string text = "Tương tác";
            Sprite icon = Art.Item(Icon.Sprout);
            var place = game.NearStation;
            if (game.AtMeteor) { text = "Nhặt đá"; icon = Art.SpiritArt(35); }
            else if (game.NearbyResident >= 0) { text = "Trò chuyện"; icon = Residents.Face(game.NearbyResident); }
            else if (place) { text = place.Action; icon = GardenHud.StationIcon(place.place); }
            else if (game.Nearest >= 0)
                switch (S.plots[game.Nearest].Stage)
                {
                    case Stage.Empty: text = "Gieo hạt"; icon = Art.Crop(S.selected); break;
                    case Stage.Dry: text = "Tưới nước"; icon = Art.Item(Icon.Water); break;
                    case Stage.Ripe: text = "Hái cây"; icon = Art.Item(Icon.Basket); break;
                    case Stage.Ruined: text = "Sửa đất"; icon = Art.Symbol(Glyph.Shovel); break;
                    default: text = "Đang lớn"; break;
                }
            action.Caption.text = text;
            action.Icon.sprite = icon;
        }

        public string Hint()
        {
            bool away = game.Away;
            for (int i = 0; i < seeds.Length; i++)
                if (S.quick[i] >= 0 && seeds[i].Hovered) return SeedInfo(S.quick[i]);
            if (wind.Hovered) return "Phong Thuật  ·  Thu hái mọi cây chín ngoài hàng đã khóa";
            if (rain.Hovered) return "Vũ Thuật  ·  Tưới cả vườn";
            if (sow.Hovered) return "Địa Thuật  ·  Gieo " + Herbs.All[S.selected].Name + " vào các ô trống";
            if (ward.Hovered) return away ? "Nhấn Space khi vòng sáng khép tới bệ đá. Sát lúc sét giáng thì không mất máu" : "Giữ Space để liên tục trấn yêu trong tầm kiếm";
            if (heal.Hovered) return "Dùng một viên đan để hồi 40% sinh lực" + (away ? "  ·  Giữa hai tia sét chỉ kịp một viên" : "");
            if (spells.Hovered) return "P  ·  Mở hoặc thu hàng thần thông";
            if (bag.Hovered) return "Giỏ đồ  ·  " + Ui.Number(S.StockCount) + " dược liệu";
            return null;
        }

        public static string SeedInfo(int kind)
        {
            var herb = Herbs.All[kind];
            return herb.Name + "  ·  Chín sau " + Herbs.Time(herb.Seconds) + "  ·  " +
                (herb.Season == Season.Any ? "Trồng quanh năm" : "Hợp mùa " + Herbs.Name(herb.Season)) + (herb.Night ? ", lớn về đêm" : "");
        }
    }
}
