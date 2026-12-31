using System;
using UnityEngine;

namespace CelestialFarm
{
    public sealed class PauseDialog : Dialog
    {
        public PauseDialog(GardenController game) : base(game) { }

        protected override void Build(string notice)
        {
            var card = Open("Pause", "Tạm dừng", 622, 694);
            Ui.Center(card, "Cấp " + S.level + "     ·     Kỷ lục " + Ui.Number(S.best) + " điểm", 26, 107, 570, 44, 21, Ui.Stone, true);
            Ui.Button(card, "Resume", "Tiếp tục", 58, 169, 506, 63, Close);
            Ui.Button(card, "Music", SoundBus.MusicOn ? "Nhạc bật" : "Nhạc tắt", 58, 254, 242, 55,
                () => { SoundBus.ToggleMusic(); Redraw(); }, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Effects", SoundBus.EffectsOn ? "Hiệu ứng bật" : "Hiệu ứng tắt", 322, 254, 242, 55,
                () => { SoundBus.ToggleEffects(); Redraw(); }, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Save", "Lưu vườn", 58, 329, 242, 55, Game.SaveButton, Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Help", "Cẩm nang", 322, 329, 242, 55, () => Game.Show(Window.Guide), Ui.Dark, Ui.Cream, 20);
            Ui.Button(card, "Start over", "Chơi lại từ đầu", 58, 405, 506, 55, () => Game.Show(Window.ConfirmRestart), Ui.Gold, Ui.Ink, 20);
            Ui.Button(card, "Logout", "Lưu và về trình đơn", 58, 482, 506, 55, Game.Leave, Ui.Teal, Ui.Cream, 20);
            Ui.Button(card, "Quit", "Lưu và thoát game", 58, 557, 506, 55, Game.Exit, Ui.Red, Ui.Cream, 20);
            Ui.Notice(card, notice.Length > 0 ? notice : "Esc để tiếp tục. Cây đã tưới vẫn lớn khi tạm dừng.", 22, 626, 578, 42, 18);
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
