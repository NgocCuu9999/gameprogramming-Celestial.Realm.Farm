using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Shown after a level-up: the new title, the herb that opened and what the level gave.
    public sealed class LevelBanner : MonoBehaviour
    {
        const float Seconds = 4.2f;
        CanvasGroup group;
        public RectTransform Panel { get; private set; }
        Text title, herb, gift, skill;
        Image picture;
        float left;

        public static LevelBanner Make(Transform root)
        {
            var card = Ui.Frame(root, "Level up", 520, 18, 560, 108);
            var banner = card.gameObject.AddComponent<LevelBanner>();
            banner.Panel = card;
            banner.group = card.gameObject.AddComponent<CanvasGroup>();
            banner.group.blocksRaycasts = false;
            Ui.Image(card, "Halo", Art.Circle, 13, 14, 80, 80, Ui.Teal);
            banner.picture = Ui.Image(card, "New herb", Art.Item(Icon.Lotus), 18, 19, 70, 70, Color.white);
            banner.title = Ui.Label(card, "", 104, 8, 268, 32, 21, Ui.LightGold, true, TextAnchor.MiddleLeft, true);
            banner.gift = Ui.Label(card, "", 377, 6, 166, 38, 15, Ui.Mint, true, TextAnchor.MiddleRight);
            banner.herb = Ui.Label(card, "", 104, 39, 439, 28, 18, Ui.Cream, true);
            banner.skill = Ui.Label(card, "", 104, 68, 439, 28, 16, Ui.Pale);
            Ui.Fit(banner.title, 14);
            Ui.Fit(banner.herb, 14);
            Ui.Fit(banner.gift, 11);
            Ui.Fit(banner.skill, 12);
            card.gameObject.SetActive(false);
            return banner;
        }

        // Several levels at once are told in one card. Only those that were reached for the first time bring gifts.
        public void Show(int level, int count, int fresh)
        {
            left = Seconds;
            Panel.gameObject.SetActive(true);
            string now = Cultivator.Title(level);
            title.text = now != Cultivator.Title(Mathf.Max(1, level - count)) ? "Đột phá " + now + "!" : "Lên cấp " + level + "  ·  " + now;
            if (fresh == 0)
            {
                picture.sprite = Art.Symbol(Glyph.Meditate);
                herb.text = "Đã lấy lại tu vi từng mất";
                gift.text = "";
                skill.text = "Cấp đã từng đạt thì không tặng lại điểm và hạt giống";
                return;
            }
            count = fresh;
            int kind = Herbs.OpenedAt(level);
            picture.sprite = kind >= 0 ? Art.Crop(kind) : Art.Symbol(Glyph.Crown);
            // Tea, fruit and water plants open beside the herb of the level.
            int extra = 0, second = -1;
            for (int i = 0; i < Herbs.Extra; i++)
                if (Herbs.BonusLevels[i] > level - count && Herbs.BonusLevels[i] <= level) { extra++; second = Herbs.Classic + i; }
            herb.text = kind < 0 ? "Đã đạt cảnh giới cao nhất" :
                count > 1 ? "Mở khóa " + (count + extra) + " loài mới, mỗi loài 2 hạt" :
                extra > 0 ? "Mở khóa " + Herbs.All[kind].Name + " và " + Herbs.All[second].Name :
                "Mở khóa " + Herbs.All[kind].Name + ", tặng 2 hạt";
            int bonus = 0;
            for (int i = 0; i < count; i++) bonus += Cultivator.LevelBonus(level - i);
            gift.text = "+" + Cultivator.PointsPerLevel * count + " điểm thuộc tính\n+" + Ui.Number(bonus) + " điểm";
            string learned = "";
            for (int i = level - count + 1; i <= level; i++)
                if (i == Field.WindLevel) learned = "Học được Phong Thuật, nhấn Q để hái mọi cây chín";
                else if (i == Field.RainLevel) learned = "Học được Vũ Thuật, nhấn R để tưới cả vườn";
                else if (i == Field.SowLevel) learned = "Học được Địa Thuật, nhấn G để gieo mọi ô trống";
                else if (i == Cultivator.MaxLevel) learned = "Lĩnh ngộ Khai tông, mở Tông môn trong J để dựng môn phái";
                else if (i > 20 && i % 20 == 1) learned = "Lĩnh ngộ " + Ascension.Gifts[(i - 21) / 20] + ", dùng bằng phím " + QuickBar.Signs[(i - 21) / 20];
            if (learned.Length == 0 && extra > 0) learned = Lineage.Group(second) + " mới: " + Benefit(second);
            skill.text = learned.Length > 0 ? learned : "Nhấn C để nâng thuộc tính, nhấn T để xem Dược Phổ";
        }

        static string Benefit(int kind) => Lineage.Tea(kind) ? "hái xong dễ lên phẩm trong 90 giây" :
            Lineage.Fruit(kind) ? "mỗi quả cho 1 mật linh để nuôi thú" : "lớn nhanh dưới mưa, hái xong tăng 30% tu vi";

        public void Hide()
        {
            left = 0;
            Panel.gameObject.SetActive(false);
        }

        void Update()
        {
            left -= Time.deltaTime;
            float shown = Seconds - left;
            group.alpha = Mathf.Clamp01(Mathf.Min(shown * 5, left * 2.5f));
            if (left <= 0) Panel.gameObject.SetActive(false);
        }
    }
}
