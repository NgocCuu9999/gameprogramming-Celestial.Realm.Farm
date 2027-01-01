using System;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    public sealed class ResultScreen : MonoBehaviour
    {
        GameSession session;
        Text error;

        void Start()
        {
            session = GameSession.Ensure();
            if (session.State == null) { session.Travel("MainMenu"); return; }
            var s = session.State;
            bool won = s.result == SeasonResult.Won;
            int unused = won ? 0 : 73, lost = won ? 0 : Cultivator.Toll(s.level);
            // The one who struck the last blow has something to say about it.
            var slayer = won || s.journey.slayer < 0 || s.journey.slayer >= s.foes.Count ? null : s.foes[s.journey.slayer];
            var root = Ui.Layer("Season results");
            Ui.Cover(root, "Scrim", Ui.Alpha(Ui.Deep, .6f));
            var card = Ui.Frame(root, "Report", 441, 72 + unused / 2, 718, 756 - unused, true);
            Ui.IconImage(card, won ? Art.Item(Icon.Lotus) : slayer != null ? Art.Portrait(slayer) : Art.Symbol(Glyph.Monster), 292, 22, 134);
            Ui.Center(card, won ? "Giao xong đơn thứ " + s.order : "Bạn đã ngã xuống", 32, 152, 654, 69, 44, won ? Ui.Dark : Ui.Red, true, true);
            string summary = won ? "Môn phái thưởng " + Ui.Number(Market.Reward(s.order)) + " nguyên thạch và " + Ui.Number(Market.Praise(s.order)) + " điểm." :
                slayer == null ? "Yêu khí quá mạnh, lần này bạn không chống nổi." : slayer.Name + " cấp " + slayer.level + "\n“" + Mockery(s, lost) + "”";
            Ui.Fit(Ui.Center(card, summary, 30, 221, 658, 58, 20, won ? Ui.Stone : Ui.Ink, !won), 14);
            Ui.Divider(card, 55, 285, 608);
            if (won)
            {
                Ui.Center(card, "Cấp " + s.level + "     ·     " + Ui.Number(s.score) + " điểm", 36, 301, 646, 52, 27, Ui.Teal, true);
                Ui.Center(card, Cultivator.Title(s.level) + "     ·     Kỷ lục " + Ui.Number(s.best) + " điểm", 30, 356, 658, 34, 21, Ui.Ink, true);
            }
            else
            {
                // From where to where the cultivation falls. Inside one layer only the levels tell the difference.
                int left = s.level - lost;
                string before = Cultivator.Title(s.level), after = Cultivator.Title(left);
                bool same = before == after;
                if (lost == 0) Ui.Center(card, before, 24, 301, 670, 52, 25, Ui.Teal, true);
                else
                {
                    Ui.Fit(Ui.Label(card, same ? "Cấp " + s.level : before, 24, 301, 300, 52, 25, Ui.Teal, true, TextAnchor.MiddleRight), 16);
                    var arrow = Ui.IconImage(card, Art.Symbol(Glyph.Arrow), 339, 307, 40);
                    arrow.color = Ui.Red;
                    Ui.CenterPivot(arrow.rectTransform);
                    arrow.rectTransform.localScale = new Vector3(-1, 1, 1);
                    Ui.Fit(Ui.Label(card, same ? "Cấp " + left : after, 394, 301, 300, 52, 25, Ui.Red, true), 16);
                }
                Ui.Fit(Ui.Center(card, lost == 0 ? "Chưa có cấp nào để mất. Vườn, tiền và đơn hàng còn nguyên." :
                    "Tụt " + lost + " cấp, " + (same ? "vẫn ở " + after : "còn cấp " + left) + ". Vườn, tiền và đơn hàng còn nguyên.", 30, 356, 658, 34, 20, Ui.Ink, true), 14);
            }
            Ui.Center(card, "Đã hái " + Ui.Number(s.harvests) + "     ·     Đã bán " + s.TotalSold + "     ·     Trấn yêu " + Ui.Number(s.repelled),
                20, 401, 678, 38, 21, Ui.Ink);
            if (won)
            {
                Ui.Button(card, "Next order", "Nhận đơn thứ " + (s.order + 1), 86, 469, 546, 67, () => Resume(x => x.NextOrder()), Ui.Teal);
                Ui.Button(card, "Again", "Chăm vườn tự do", 86, 550, 546, 61, () => Resume(x => x.result = SeasonResult.FreePlay), Ui.Gold, Ui.Deep);
            }
            else Ui.Button(card, "Again", "Hồi sinh ở tế đàn", 86, 469, 546, 67, () => Revive(lost), Ui.Teal);
            Ui.Button(card, "Menu", "Về trình đơn", 86, 625 - unused, 546, 58, Menu, Ui.Dark);
            error = Ui.Center(card, "", 28, 692 - unused, 662, 40, 18, Ui.Red);
            SoundBus.Play(won ? Cue.Win : Cue.Lose);
        }

        // Somebody at level 1 has nothing to lose and is not teased about a lost realm.
        static string Mockery(FarmState s, int lost) => Taunts.Pick(Taunts.Victory, lost == 0 ? 0 : s.repelled + s.level + s.journey.slayer);

        void Revive(int lost)
        {
            if (!session.Resume(x => x.Recover(), out string message)) { error.text = message; return; }
            session.Revived = true;
            session.Notice = "Bạn tỉnh lại ở Tế Đàn Hồi Sinh" + (lost == 0 ? "." : ", tụt " + lost + " cấp, còn " + Cultivator.Title(session.State.level) + ".");
        }

        void Resume(Action<FarmState> change)
        {
            if (!session.Resume(change, out string message)) error.text = message;
        }

        void Menu()
        {
            if (session.Save(out string message)) session.LogOut();
            else error.text = message;
        }
    }
}
