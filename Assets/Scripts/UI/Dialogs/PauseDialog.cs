using System;
using UnityEngine;

namespace CelestialFarm
{
    public sealed class PauseDialog : Dialog
    {
        public PauseDialog(GardenController game) : base(game) { }

        protected override void Build(string notice)
        {
            var card = Open("Pause", "Tạm dừng", 622, 824);
            Ui.Center(card, "Cấp " + S.level + "     ·     Kỷ lục " + Ui.Number(S.best) + " điểm", 26, 107, 570, 44, 21, Ui.Stone, true);
            Ui.Button(card, "Resume", "Tiếp tục", 58, 169, 506, 63, Close);
            Ui.Button(card, "Music", SoundBus.MusicOn ? "Nhạc bật" : "Nhạc tắt", 58, 254, 242, 55,
                () => { SoundBus.ToggleMusic(); Redraw(); }, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Effects", SoundBus.EffectsOn ? "Hiệu ứng bật" : "Hiệu ứng tắt", 322, 254, 242, 55,
                () => { SoundBus.ToggleEffects(); Redraw(); }, Ui.Dark, Ui.Cream, 20);
            for (int i = 0; i < 2; i++)
            {
                bool music = i == 0;
                int x = 58 + i * 264;
                Ui.Button(card, "Lower " + i, "−", x, 319, 57, 43, () => { SoundBus.Adjust(music, -10); Redraw(); }, Ui.Teal, Ui.Cream, 22);
                Ui.Center(card, (music ? SoundBus.MusicLevel : SoundBus.EffectLevel) + "%", x + 58, 319, 126, 43, 19, Ui.Dark, true);
                Ui.Button(card, "Louder " + i, "+", x + 185, 319, 57, 43, () => { SoundBus.Adjust(music, 10); Redraw(); }, Ui.Teal, Ui.Cream, 22);
            }
            Ui.Button(card, "Save", Game.Practice ? "Vườn mẫu không lưu" : "Lưu vườn", 58, 390, 242, 55, Game.SaveButton, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Help", "Cẩm nang", 322, 390, 242, 55, () => Game.Show(Window.Guide), Ui.Dark, Ui.Cream, 20);
            var hud = Game.GetComponent<GardenHud>();
            Ui.Button(card, "Auto hide", "Tự ẩn giao diện sau 60 giây  ·  " + (hud.AutoHide ? "Bật" : "Tắt"), 58, 463, 506, 55,
                () => { hud.ToggleAutoHide(); Redraw(); }, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Start over", Game.Practice ? "Đặt lại vườn mẫu" : "Chơi lại từ đầu", 58, 536, 506, 55, () => Game.Show(Window.ConfirmRestart), Ui.Gold, Ui.Ink, 20);
            Ui.Button(card, "Logout", Game.Practice ? "Rời vườn mẫu" : "Lưu và về trình đơn", 58, 609, 506, 55, Game.Leave, Ui.Teal, Ui.Cream, 20);
            Ui.Button(card, "Quit", Game.Practice ? "Thoát game" : "Lưu và thoát game", 58, 682, 506, 55, Game.Exit, Ui.Red, Ui.Cream, 20);
            Ui.Notice(card, notice.Length > 0 ? notice : "Esc để tiếp tục. Cây đã tưới vẫn lớn khi tạm dừng.", 22, 749, 578, 48, 18);
        }
    }

    public sealed class GuideDialog : Dialog
    {
        public GuideDialog(GardenController game) : base(game) { }
        protected override void Build(string notice) => Guide.Show(Root, Close);
    }

    // Asks before something is lost for good.
    public sealed class ConfirmDialog : Dialog
    {
        readonly string title, body, answer;
        readonly Window back;
        readonly Action accept;

        public ConfirmDialog(GardenController game, string title, string body, string answer, Window back, Action accept) : base(game)
        {
            this.title = title;
            this.body = body;
            this.answer = answer;
            this.back = back;
            this.accept = accept;
        }

        protected override void Build(string notice)
        {
            var card = Guide.Modal(Root, "Confirmation", title, 668, 382, () => Game.Show(back));
            Ui.Center(card, notice.Length > 0 ? notice : body, 62, 122, 544, 124, 21, Ui.Ink);
            Ui.Button(card, "Cancel", "Quay lại", 59, 272, 262, 64, () => Game.Show(back));
            Ui.Button(card, "Confirm", answer, 345, 272, 262, 64, accept, Ui.Red, Ui.Cream);
        }
    }
}
