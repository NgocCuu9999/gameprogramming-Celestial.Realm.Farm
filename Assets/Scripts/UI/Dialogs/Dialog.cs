using System;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // One window over the garden. It is drawn again after every action, so it never shows old numbers.
    public abstract class Dialog
    {
        protected readonly GardenController Game;
        protected RectTransform Root { get; private set; }
        protected FarmState S => Game.State;
        protected Farm Farm => Game.Farm;

        protected Dialog(GardenController game) => Game = game;

        public void Draw(RectTransform root, string notice)
        {
            Root = root;
            Build(notice ?? "");
        }

        protected abstract void Build(string notice);
        // The window comes up, in contrast to being drawn again.
        public virtual void Opened() { }
        // Mouse wheel and arrow keys turn pages.
        public virtual void Turn(int step) { }

        protected void Close() => Game.Show(Window.None);
        protected void Redraw() => Game.Show(Game.Panel);
        protected RectTransform Open(string name, string title, int width, int height) =>
            Guide.Modal(Root, name, title, width, height, Close);

        // Both currencies. The second one only shows up when there is a way to earn it.
        protected void Purse(Transform card)
        {
            Ui.IconImage(card, Art.Item(Icon.Stone), 38, 27, 43);
            Ui.Fit(Ui.Label(card, Ui.Number(S.stones), 86, 29, 118, 39, 25, Ui.Teal, true), 15);
            if (S.Peak < Raid.From && S.journey.crystals == 0) return;
            Ui.IconImage(card, Art.SpiritArt(48), 208, 27, 43);
            Ui.Fit(Ui.Label(card, Ui.Number(S.journey.crystals), 256, 29, 80, 39, 25, Ui.Jade, true), 15);
        }

        protected static Sprite GatePill(int level) => Art.SpiritArt(50 + Mathf.Clamp(Ascension.Gate(level), 0, Ascension.Gates - 1));
        static readonly Glyph[] Doses = { Glyph.Insight, Glyph.Power, Glyph.Root, Glyph.Meditate, Glyph.Guard, Glyph.Essence, Glyph.Gale };
        // The same medicine has the same picture at the furnace and at the counter.
        protected Sprite Dose(Medicine item) => item == Medicine.Gate ? GatePill(S.level) : item == Medicine.Healing ? Art.Item(Icon.Pill) :
            Art.Symbol(Doses[item - Medicine.Insight]);

        // The five ranks and the four newer groups. The book and the market sort their herbs the same way.
        protected static readonly string[] Shelves = { "Tất cả", "Phàm", "Linh", "Huyền", "Địa", "Thiên", "Trà", "Quả", "Thủy", "Dị chủng" };
        protected static bool OnShelf(int kind, int shelf) => shelf < 0 || shelf < 5 && (int)Herbs.All[kind].Rank == shelf ||
            shelf == 5 && Lineage.Tea(kind) || shelf == 6 && Lineage.Fruit(kind) || shelf == 7 && Lineage.Water(kind) || shelf == 8 && kind >= Herbs.Secret;

        // A square with a picture and a number, framed in the colour of the rank.
        protected static Button Cell(Transform parent, string name, Sprite sprite, float x, float y, float size, int rank,
            string corner, bool chosen, Action click, bool unknown = false)
        {
            var frame = Ui.Image(parent, name, Art.Pill, x, y, size, size, unknown ? Ui.Stone : Ui.Tone(rank, true));
            Ui.Image(frame.transform, "Paper", Art.Pill, 3, 3, size - 6, size - 6, chosen ? Ui.LightGold : unknown ? Ui.Silver : Ui.Cream);
            var picture = Ui.IconImage(frame.transform, sprite, 6, 4, size - 12);
            if (unknown) picture.color = Ui.Alpha(Ui.Deep, .55f);
            if (!string.IsNullOrEmpty(corner))
            {
                float width = Mathf.Max(28, corner.Length * 9 + 12);
                Ui.Box(frame.transform, size - width + 3, size - 21, width, 23, Ui.Deep, true);
                Ui.Center(frame.transform, corner, size - width + 3, size - 22, width, 23, 14, Ui.Cream, true);
            }
            return Ui.Bind(frame, click);
        }

        protected static void Fact(Transform card, string name, string value, float x, float y, float width)
        {
            Ui.Label(card, name, x, y, width * .56f, 30, 17, Ui.Stone);
            Ui.Fit(Ui.Label(card, value, x + width * .44f, y, width * .56f, 30, 18, Ui.Ink, true, TextAnchor.MiddleRight), 12);
        }

        protected static string Percent(float value) => (value * 100).ToString("0.#").Replace('.', ',') + "%";
        protected static string Decimal(float value) => value.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
    }

    // Which part of a long list is open.
    public sealed class Pager
    {
        int page, pages = 1;

        public int First(int count, int size)
        {
            pages = Mathf.Max(1, (count + size - 1) / size);
            page = Mathf.Clamp(page, 0, pages - 1);
            return page * size;
        }

        public void Go(int to) => page = to;

        public bool Turn(int step)
        {
            int to = Mathf.Clamp(page + step, 0, pages - 1);
            if (to == page) return false;
            page = to;
            return true;
        }

        public void Draw(Transform card, string name, float x, float y, Action<int> turn)
        {
            Ui.Available(Ui.Button(card, name + " back", "<", x, y, 50, 46, () => turn(-1), Ui.Dark, Ui.Cream, 24), page > 0);
            Ui.Center(card, "Trang " + (page + 1) + "/" + pages, x + 52, y, 118, 46, 17, Ui.Ink, true);
            Ui.Available(Ui.Button(card, name + " next", ">", x + 172, y, 50, 46, () => turn(1), Ui.Dark, Ui.Cream, 24), page < pages - 1);
        }
    }
}
