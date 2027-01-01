using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Open only on request. Shortcuts use the same controller paths as the keyboard.
    sealed class GardenMenu
    {
        readonly GardenController game;
        FarmState S => game.State;
        readonly Text hint, hintTitle;
        readonly Image guideFox;
        readonly HudButton story, realm, events;
        public RectTransform Panel { get; }

        public GardenMenu(GardenController game, Transform right, System.Action close, System.Action showMap)
        {
            this.game = game;
            Panel = Ui.Frame(right, "Garden menu", 1144, 376, 432, 406);
            Ui.Label(Panel, "Chức năng", 20, 9, 340, 38, 23, Ui.LightGold, true, TextAnchor.MiddleLeft, true);
            Ui.Button(Panel, "Close menu", "×", 380, 10, 38, 34, close, Ui.Teal, Ui.Cream, 25);
            Item(0, "Herbal", Art.Symbol(Glyph.Book), "T", "Dược Phổ", () => game.Show(Window.Herbal));
            Item(1, "Objectives", Art.Symbol(Glyph.Orders), "O", "Đơn hàng", () => game.Show(Window.Orders));
            Item(2, "Show map", Art.Item(Icon.Scroll), "F2", "Bản đồ", showMap);
            Item(3, "Help", Art.Symbol(Glyph.Insight), "H", "Cẩm nang", () => game.Show(Window.Guide));
            story = Item(4, "Journal", Art.SpiritArt(47), "J", "Tiên lộ", () => game.Journal(JourneyTab.Story));
            Item(5, "Stats", Art.Symbol(Glyph.Body), "C", "Thuộc tính", () => game.Show(Window.Stats));
            realm = Item(6, "Realm", Art.Symbol(Glyph.Meditate), "Y", "Cảnh giới", () => game.Journal(JourneyTab.Realm));
            events = Item(7, "Events", Art.SpiritArt(35), "I", "Kỳ ngộ", () => game.Journal(JourneyTab.Events));
            Item(8, "Formations", Art.SpiritArt(44), "Z", "Trận pháp", () => game.Journal(JourneyTab.Formations));
            Item(9, "Alchemy", Art.Symbol(Glyph.Cauldron), "U", "Luyện đan", () => game.Journal(JourneyTab.Alchemy));
            Item(10, "Pets", Art.SpiritArt(4), "N", "Linh thú", () => game.Journal(JourneyTab.Pets));
            Item(11, "Sky details", Art.Symbol(Glyph.Sky), "L", "Thiên thời", () => game.Show(Window.Sky));

            var fox = Ui.Image(Panel, "Meet fox", Art.Pill, 14, 293, 404, 99, Ui.Deep);
            guideFox = Ui.IconImage(fox.transform, Art.SpiritArt(0), 8, 18, 62);
            hintTitle = Ui.Label(fox.transform, "", 76, 3, 317, 28, 17, Ui.LightGold, true);
            hint = Ui.Label(fox.transform, "", 76, 30, 317, 62, 16, Ui.Pale);
            Ui.Fit(hint, 13);
            Ui.Bind(fox, () => game.Talk(7));
            Panel.gameObject.SetActive(false);
        }

        HudButton Item(int number, string id, Sprite icon, string key, string text, System.Action action) =>
            new HudButton(Panel, id, 14 + number % 4 * 103, 53 + number / 4 * 80, 95, icon, key, text, action);

        public void Refresh()
        {
            if (!Panel.gameObject.activeSelf) return;
            story.Plate.color = game.Farm.Chronicle.Complete ? Ui.Jade : Ui.Teal;
            realm.Plate.color = game.Farm.Hero.Waiting ? Ui.Jade : Ui.Teal;
            events.Plate.color = S.journey.festival == Festival.None ? Ui.Teal : Ui.Jade;
            UpdateHint();
        }

        void UpdateHint()
        {
            bool danger = S.HasFoes;
            guideFox.sprite = Art.SpiritArt(Companions.Level(S, Spirit.Fox) == 9 ? 12 : 0);
            hintTitle.color = danger ? Ui.Coral : Ui.LightGold;
            hintTitle.text = danger ? "Yêu quái tới!" : "Bạch Mi";
            if (S.journey.Trial)
            {
                hintTitle.text = "Vượt thiên kiếp";
                hint.text = "Di chuyển ra ngoài vòng sét. Nhấn F khi cần hồi máu.";
                return;
            }
            if (danger)
                hint.text = game.Battlefield.InReach ? "Đã vào tầm kiếm. Giữ Space để trấn yêu!" :
                    S.health < game.Farm.Hero.MaxHealth * .35f ? "Máu còn ít. Nhấn F dùng đan hoặc chạy đến Linh Tuyền phía đông bắc." :
                    "Né vùng đỏ. Giữ Space để trấn yêu. Nhấn V nếu đã lập trận công kích.";
            else if (game.NeedsRescue) hint.text = "Cạn vốn rồi! Mở chợ bằng M để nhận hạt miễn phí nhé.";
            else if (S.harvests == 0) hint.text = "Nhấp cây hoa trắng để hái. Hoặc đi bằng WASD và nhấn E.";
            else if (game.Farm.Chronicle.Complete) hint.text = "Đã xong mục tiêu chương " + (S.journey.chapter + 1) + ". Mở Tiên lộ để nhận thưởng.";
            else if (S.journey.chapter == 1 && S.journey.learnedArrays == 0) hint.text = "Nhấn Z, chọn Hàng 2 và gieo Liệt Hỏa. Tưới cả ba cây nhé!";
            else if (game.Farm.Hero.Waiting) hint.text = "Hãy luyện đan ở lò rồi nhấn Y để độ kiếp.";
            else if (S.traitPoints >= 6) hint.text = "Bạn còn " + S.traitPoints + " điểm thuộc tính. Nhấn C để nâng sức mạnh.";
            else if (S.result == SeasonResult.FreePlay) hint.text = "Tự do chăm vườn. Nhấn O khi muốn nhận đơn mới.";
            else if (S.StockCount >= 4) hint.text = "Giỏ đã có " + S.StockCount + " cây. Nhấn M để bán và tính vào đơn hàng.";
            else if (S.expansions < Beds.Expansions && S.stones >= Beds.Price(S.expansions) * 1.3f)
                hint.text = "Đủ linh thạch mở " + Beds.Name(S.expansions) + " rồi. Nhấp vào biển gỗ trên khoảnh đất đó.";
            else if (S.level < Field.WindLevel) hint.text = "Gieo hạt rồi tưới một lần, cây tự lớn. Lên cấp 2 sẽ có Phong Thuật.";
            else if (S.level < Field.RainLevel) hint.text = "Nhấn Q để hái mọi cây chín. Cấp 3 mở Vũ Thuật tưới cả vườn.";
            else if (S.level < Field.SowLevel) hint.text = "Nhấn T xem Dược Phổ. Loài hiếm chín lâu nhưng cho nhiều tu vi hơn.";
            else hint.text = "Trồng cây đúng mùa lớn nhanh hơn 25%. Nhấn L để xem thiên thời.";
        }
    }
}
