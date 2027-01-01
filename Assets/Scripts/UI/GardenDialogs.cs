using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    public enum Window { None, Bag, Market, Herbal, Stats, Sky, Orders, Furnace, Guide, Pause, ConfirmRestart, ConfirmUproot, Journal, Conversation }

    // Knows which class draws which window. A new window only needs a line here.
    public sealed class GardenDialogs
    {
        readonly RectTransform root;
        readonly Dictionary<Window, Dialog> windows;
        Window open;
        public MarketDialog Market { get; }
        public JournalDialog Journal { get; }

        public GardenDialogs(GardenController game, RectTransform container)
        {
            root = container;
            Market = new MarketDialog(game);
            Journal = new JournalDialog(game);
            windows = new Dictionary<Window, Dialog>
            {
                { Window.Conversation, new ResidentDialog(game) }, { Window.Journal, Journal }, { Window.Bag, new BagDialog(game) }, { Window.Market, Market }, { Window.Herbal, new HerbalDialog(game) },
                { Window.Stats, new StatsDialog(game) }, { Window.Sky, new SkyDialog(game) }, { Window.Orders, new OrdersDialog(game) },
                { Window.Furnace, new FurnaceDialog(game) }, { Window.Guide, new GuideDialog(game) }, { Window.Pause, new PauseDialog(game) },
                {
                    Window.ConfirmRestart, new ConfirmDialog(game, game.Practice ? "Đặt lại vườn mẫu?" : "Chơi lại từ đầu?",
                        game.Practice ? "Tiến trình thử sẽ được đặt lại. Vườn của tài khoản và vườn khách vẫn giữ nguyên." :
                        "Vườn, giỏ đồ, cấp độ, thuộc tính và nguyên thạch sẽ mất hết. Bạn chỉ giữ được tài khoản và kỷ lục điểm.", "Chơi lại", Window.Pause, game.Restart)
                },
                {
                    Window.ConfirmUproot, new ConfirmDialog(game, "Nhổ cây này?", "Cây chưa chín và hạt giống sẽ mất.", "Nhổ bỏ", Window.None, game.Uproot)
                }
            };
        }

        public void Draw(Window panel, string notice)
        {
            Ui.Clear(root);
            bool fresh = panel != open;
            open = panel;
            if (panel == Window.None) return;
            if (fresh) windows[panel].Opened();
            windows[panel].Draw(root, notice);
        }

        public void Turn(int step)
        {
            if (open != Window.None) windows[open].Turn(step);
        }
    }
}
