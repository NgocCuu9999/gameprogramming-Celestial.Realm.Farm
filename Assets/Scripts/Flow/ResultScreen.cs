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
            Ui.Image(root, "Scrim", null, 0, 0, 1600, 900, Ui.Alpha(Ui.Deep, .6f));
            var card = Ui.Frame(root, "Report", 441, 72 + unused / 2, 718, 756 - unused, true);
            Ui.IconImage(card, Art.Item(won ? Icon.Lotus : Icon.Spirit), 292, 22, 134);
            Ui.Center(card, won ? "Một vụ bội thu" : "Vườn đã thất thủ", 32, 152, 654, 69, 46, won ? Ui.Dark : Ui.Red, true, true);
            string summary = won ? "Dược Các đã nhận đủ ba loại linh dược." : "Yêu linh đã lấy hết sinh lực. Hãy thử một vụ mới.";
            Ui.Center(card, summary, 22, 228, 674, 43, 21, Ui.Stone);
            Ui.Divider(card, 55, 285, 608);
            Ui.Center(card, "Vụ " + s.season + "     ·     " + s.Realm + "     ·     " + s.score + " điểm", 36, 301, 646, 52, 27, Ui.Teal, true);
            Ui.Center(card, "Kỷ lục " + s.best + " điểm", 60, 358, 598, 34, 22, Ui.Ink, true);
            Ui.Center(card, "Đã hái " + s.harvests + "     ·     Đã bán " + s.TotalSold + "     ·     Trấn yêu " + s.repelled,
                20, 401, 678, 38, 21, Ui.Ink);
            Ui.Button(card, "Again", won ? "Chăm vườn tự do" : "Chơi lại", 86, 469, 546, 67, won ? Continue : (System.Action)Restart, Ui.Teal);
            if (won) Ui.Button(card, "Restart", "Bắt đầu vụ mới", 86, 550, 546, 61, Restart, Ui.Gold, Ui.Deep);
            Ui.Button(card, "Menu", "Về trình đơn", 86, 625 - unused, 546, 58, Menu, Ui.Dark);
            error = Ui.Center(card, "", 28, 692 - unused, 662, 40, 18, Ui.Red);
            SoundBus.Play(won ? Cue.Win : Cue.Lose);
        }

        void Restart()
        {
            if (!session.Restart(out string message)) error.text = message;
        }

        void Continue()
        {
            session.State.result = SeasonResult.FreePlay;
            if (session.Save(out string message)) session.Travel("Garden");
            else { session.State.result = SeasonResult.Won; error.text = message; }
        }

        void Menu()
        {
            if (session.Save(out string message)) session.LogOut();
            else error.text = message;
        }
    }
}
