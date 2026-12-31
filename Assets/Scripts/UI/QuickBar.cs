using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Powers of the realm, the technique of the path and the discharge of a formation, one click or one key away.
    // The bar only appears once there is something to cast.
    public sealed class QuickBar
    {
        // In the order of Rite. 1 to 5 hold the seeds, so the row of numbers simply goes on.
        public static readonly KeyCode[] Keys =
        {
            KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9, KeyCode.Alpha0,
            KeyCode.Minus, KeyCode.Equals, KeyCode.LeftBracket, KeyCode.RightBracket
        };
        public static readonly string[] Signs = { "6", "7", "8", "9", "0", "-", "=", "[", "]" };

        sealed class Slot
        {
            public RectTransform root;
            public Image plate, icon;
            public Text wait;
        }

        const int Discharge = 0, Technique = 1, Rites = 2;
        const float Side = 54, Step = 60, Top = 662;
        readonly GardenController game;
        readonly Slot[] slots = new Slot[Rites + 9];
        public RectTransform Panel { get; }
        FarmState S => game.State;
        Journey J => S.journey;

        // What the slot under the mouse does, for the line of text below the bar.
        public string Hint { get; private set; }

        public QuickBar(GardenController controller, Transform sheet)
        {
            game = controller;
            Panel = Ui.Rect(sheet, "Powers", 0, Top, Side, Side);
            for (int i = 0; i < slots.Length; i++)
            {
                int k = i;
                slots[i] = Make(i == Discharge ? "V" : i == Technique ? "K" : Signs[i - Rites], "Power slot " + i, () => Cast(k));
            }
            Panel.gameObject.SetActive(false);
        }

        Slot Make(string sign, string name, System.Action click)
        {
            var root = Ui.Rect(Panel, name, 0, 0, Side, Side);
            Ui.Shadow(Ui.Image(root, "Rim", Art.Pill, 0, 0, Side, Side, Ui.Line), Ui.Alpha(Ui.Deep, .45f));
            var plate = Ui.Image(root, "Cast", Art.Pill, 2, 2, Side - 4, Side - 4, Ui.Teal);
            var icon = Ui.IconImage(root, Art.Symbol(Glyph.Star), 9, 9, 36);
            Ui.Box(root, -4, -5, 21, 20, Ui.Deep, true);
            Ui.Center(root, sign, -4, -6, 21, 20, 14, Ui.Cream, true);
            var wait = Ui.Center(root, "", 0, 30, Side, 23, 15, Ui.LightGold, true);
            var edge = wait.gameObject.AddComponent<Outline>();
            edge.effectColor = Ui.Deep;
            edge.effectDistance = new Vector2(1.4f, -1.4f);
            Ui.Bind(plate, click);
            return new Slot { root = root, plate = plate, icon = icon, wait = wait };
        }

        void Cast(int slot)
        {
            if (slot == Discharge) game.Discharge();
            else if (slot == Technique) game.CastTechnique();
            else game.QuickCast((Rite)(slot - Rites));
        }

        public void Refresh()
        {
            int lines = Arrays.Active(S), count = 0;
            bool fire = (lines & (1 << (int)Formation.Fire)) != 0, thunder = (lines & (1 << (int)Formation.Thunder)) != 0;
            Hint = null;
            count = Show(Discharge, count, fire || thunder, Art.SpiritArt(40 + (int)(fire ? Formation.Fire : Formation.Thunder)), J.arrayWait, S.HasFoes, false,
                "Kích trận", fire ? "Nổ lửa quanh Liệt Hỏa Trận" : "Gọi sét xuống mọi yêu quái");
            bool learned = (J.skills & 8) != 0;
            count = Show(Technique, count, learned, Art.Symbol(Glyph.Star), J.techniqueWait, true, J.techniqueTime > 0,
                learned ? Ascension.Skills[(int)J.path - 1, 3] : "", learned ? Ascension.Details[(int)J.path - 1, 3] : "");
            for (int i = 0; i < Keys.Length; i++)
            {
                var rite = (Rite)i;
                count = Show(Rites + i, count, S.level >= Ascension.Required(rite), Picture(rite), game.Farm.Ascension.Wait(rite), Usable(rite), Running(rite),
                    Ascension.Gifts[i], rite == Rite.Field ? Pocket() : Ascension.Notes[i]);
            }
            if (Panel.gameObject.activeSelf != count > 0) Panel.gameObject.SetActive(count > 0);
            if (count == 0) return;
            float width = count * Step - (Step - Side);
            Panel.sizeDelta = new Vector2(width, Side);
            Panel.anchoredPosition = new Vector2((Ui.Width - width) / 2, -Top);
        }

        int Show(int index, int place, bool owned, Sprite picture, float wait, bool usable, bool running, string title, string note)
        {
            var slot = slots[index];
            if (slot.root.gameObject.activeSelf != owned) slot.root.gameObject.SetActive(owned);
            if (!owned) return place;
            slot.root.anchoredPosition = new Vector2(place * Step, 0);
            slot.icon.sprite = picture;
            slot.icon.color = wait > 0 || !usable ? Ui.Alpha(Color.white, .4f) : Color.white;
            slot.plate.color = running ? Ui.Jade : wait > 0 || !usable ? Ui.Deep : Ui.Teal;
            slot.wait.text = wait > 0 ? Herbs.Time(wait) : "";
            if (RectTransformUtility.RectangleContainsScreenPoint(slot.root, Input.mousePosition))
                Hint = title + "  ·  " + (wait > 0 ? "Hồi sau " + Herbs.Time(wait) : note.TrimEnd('.'));
            return place + 1;
        }

        Sprite Picture(Rite rite) => rite == Rite.Field && J.pocket.kind >= 0 ? Art.Crop(J.pocket.kind) : Art.Gift(rite);

        bool Usable(Rite rite) =>
            rite == Rite.Storm ? S.HasFoes : rite == Rite.Revive ? J.lastSeed >= 0 :
            rite != Rite.Field || (J.pocket.kind < 0 ? S.seeds[S.selected] > 0 : J.pocket.Stage == Stage.Ripe);

        bool Running(Rite rite)
        {
            switch (rite)
            {
                case Rite.Flight: return J.mounted;
                case Rite.Blades: return J.blades > 0;
                case Rite.Clone: return J.copy > 0;
                case Rite.Field: return J.pocket.Stage == Stage.Ripe;
                case Rite.Union: return J.fusion > 0;
                case Rite.Time: return J.haste > 0;
                default: return false;
            }
        }

        string Pocket()
        {
            var plot = J.pocket;
            if (plot.kind < 0) return "Gieo hạt " + Herbs.All[S.selected].Name + " vào ô linh điền riêng";
            return Herbs.All[plot.kind].Name + (plot.Stage == Stage.Ripe ? " đã chín, nhấn để thu" : " còn " + Herbs.Time(game.Farm.Field.Remaining(plot) * .5));
        }
    }
}
