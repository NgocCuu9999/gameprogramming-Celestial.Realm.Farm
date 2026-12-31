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
            int unused = won ? 0 : 73;
            var root = Ui.Layer("Season results");
            Ui.Cover(root, "Scrim", Ui.Alpha(Ui.Deep, .6f));
            var card = Ui.Frame(root, "Report", 441, 72 + unused / 2, 718, 756 - unused, true);
            Ui.IconImage(card, won ? Art.Item(Icon.Lotus) : Art.Symbol(Glyph.Monster), 292, 22, 134);
            Ui.Center(card, won ? "Giao xong đơn thứ " + s.order : "Vườn đã thất thủ", 32, 152, 654, 69, 44, won ? Ui.Dark : Ui.Red, true, true);
            string summary = won ? "Môn phái thưởng " + Ui.Number(Market.Reward(s.order)) + " linh thạch và " + Ui.Number(Market.Praise(s.order)) + " điểm." :
                "Chơi lại sẽ mất một phần năm linh thạch và tiến độ đơn hàng. Cấp độ và vườn còn nguyên.";
            Ui.Fit(Ui.Center(card, summary, 30, 226, 658, 50, 20, Ui.Stone), 14);
            Ui.Divider(card, 55, 285, 608);
            Ui.Center(card, "Cấp " + s.level + "     ·     " + Ui.Number(s.score) + " điểm", 36, 301, 646, 52, 27, Ui.Teal, true);
            Ui.Center(card, Cultivator.Title(s.level) + "     ·     Kỷ lục " + Ui.Number(s.best) + " điểm", 30, 356, 658, 34, 21, Ui.Ink, true);
            Ui.Center(card, "Đã hái " + Ui.Number(s.harvests) + "     ·     Đã bán " + s.TotalSold + "     ·     Trấn yêu " + Ui.Number(s.repelled),
                20, 401, 678, 38, 21, Ui.Ink);
            if (won)
            {
                Ui.Button(card, "Next order", "Nhận đơn thứ " + (s.order + 1), 86, 469, 546, 67, () => Resume(x => x.NextOrder()), Ui.Teal);
                Ui.Button(card, "Again", "Chăm vườn tự do", 86, 550, 546, 61, () => Resume(x => x.result = SeasonResult.FreePlay), Ui.Gold, Ui.Deep);
            }
            else Ui.Button(card, "Again", "Chơi lại", 86, 469, 546, 67, () => Resume(x => x.Recover()), Ui.Teal);
            Ui.Button(card, "Menu", "Về trình đơn", 86, 625 - unused, 546, 58, Menu, Ui.Dark);
            error = Ui.Center(card, "", 28, 692 - unused, 662, 40, 18, Ui.Red);
            SoundBus.Play(won ? Cue.Win : Cue.Lose);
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
