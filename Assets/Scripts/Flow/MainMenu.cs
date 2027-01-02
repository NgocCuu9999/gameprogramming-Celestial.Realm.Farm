using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CelestialFarm
{
    public sealed class MainMenu : MonoBehaviour
    {
        GameSession session;
        RectTransform content, foot, overlay;
        InputField account, password, confirmation;
        Text status;
        bool busy, isForm, registering, guide;
        string lastName = "";

        void Start()
        {
            session = GameSession.Ensure();
            var canvas = Ui.Layer("Main menu").parent;
            var left = Ui.Sheet(canvas, "Top left corner", 0, 1);
            Ui.Image(left, "Shade", Gradient(), 0, -3200, 880, 7300, Color.white);
            content = Ui.Rect(left, "Content", 0, 0, Ui.Width, Ui.Height);
            foot = Ui.Sheet(canvas, "Bottom left corner", 0, 0);
            overlay = Ui.Sheet(canvas, "Overlays", .5f, .5f);
            ShowHome();
        }

        static Sprite Gradient()
        {
            var t = new Texture2D(128, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int x = 0; x < 128; x++) t.SetPixel(x, 0, Ui.Alpha(Art.ColorOf("062D35"),
                .69f * Mathf.SmoothStep(1, 0, x / 127f)));
            t.Apply(false, true);
            return Sprite.Create(t, new Rect(0, 0, 128, 1), Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect);
        }

        void ShowHome()
        {
            isForm = guide = busy = false;
            Clear();
            Ui.Clear(overlay);
            var logo = Ui.Image(content, "Linh Dược Cốc", Art.Whole("Logo"), 64, 96, 550, 276, Color.white);
            logo.preserveAspect = true;
            var sub = Ui.Center(content, "C E L E S T I A L    R E A L M    F A R M", 60, 374, 560, 37, 18, Ui.Cream, true);
            Ui.Shadow(sub, Ui.Deep);
            MenuButton("Login", "Đăng nhập", 456, () => Form(false), true);
            MenuButton("Register", "Đăng ký", 543, () => Form(true), false);
            MenuButton("Guest", "Chơi khách", 630, Guest, false);
            Ui.Button(content, "Practice", "Thử vườn mẫu", 180, 715, 320, 53, OpenPractice, Ui.Teal, Ui.Cream, 21, Art.Symbol(Glyph.Meditate));
            status = Ui.Center(content, "", 26, 769, 630, 30, 17, Ui.Cream, true);
            Ui.Shadow(status, Ui.Deep);
            Ui.Button(foot, "Guide", "Cẩm nang", 62, 805, 178, 54, OpenGuide, Ui.Dark, Ui.Cream, 20, Art.Item(Icon.Scroll));
            Ui.Button(foot, "Music", SoundBus.MusicOn ? "Nhạc bật" : "Nhạc tắt", 252, 805, 160, 54,
                () => { SoundBus.ToggleMusic(); ShowHome(); }, Ui.Dark, Ui.Cream, 20);
            Ui.Button(foot, "Quit", "Thoát", 424, 805, 134, 54, GameSession.Quit, Ui.Dark, Ui.Cream, 20);
        }

        void Clear()
        {
            Ui.Clear(content);
            Ui.Clear(foot);
        }

        void MenuButton(string name, string text, float y, Action click, bool primary)
        {
            var border = Ui.Image(content, name + " border", Art.Panel, 145, y, 390, 73, Ui.Gold);
            Ui.Shadow(border, Ui.Alpha(Ui.Deep, .62f), 0, -5);
            var b = Ui.Button(content, name, text, 148, y + 3, 384, 67, click, primary ? Ui.LightGold : Ui.Dark,
                primary ? Ui.Deep : Ui.Cream, 27);
            for (int i = 0; i < 2; i++)
                Ui.Image(b.transform, "Star", Art.Sparkle, i == 0 ? 28 : 334, 22, 22, 22, primary ? Ui.Teal : Ui.Gold);
        }

        void OpenPractice()
        {
            if (busy || guide) return;
            guide = true;
            var panel = Guide.Modal(overlay, "Practice garden", "Chọn vườn mẫu", 1080, 612, CloseGuide);
            string[] names = { "Độ thiên kiếp", "Trấn thủ bốn mùa", "Khai tông lập phái" };
            string[] notes = { "Bước qua Cổng Độ Kiếp phía bắc, đứng trên tế đàn đỡ ba tia sét để vào Trúc Cơ.", "Chọn đạo tu, lập trận và rèn pháp bảo rồi đi đánh trấn thủ bằng phím I.", "Mở J, đến Tông môn và giao việc cho ba đệ tử. Dùng Y thử đủ phép." };
            int[] levels = { 20, 61, 201 };
            Sprite[] icons = { Art.Symbol(Glyph.Storm), Art.SpiritArt(24), Art.Symbol(Glyph.Crown) };
            for (int i = 0; i < 3; i++)
            {
                int level = levels[i], x = 36 + i * 340;
                Ui.Box(panel, x, 118, 328, 396, Ui.Paper);
                Ui.IconImage(panel, icons[i], x + 90, 127, 145);
                Ui.Center(panel, names[i], x + 12, 276, 304, 48, 24, Ui.Teal, true);
                Ui.Fit(Ui.Center(panel, notes[i], x + 21, 324, 286, 92, 18, Ui.Ink), 15);
                Ui.Button(panel, "Sample " + level, "Chơi cấp " + level, x + 20, 435, 288, 58, () => session.TryGarden(level), Ui.Dark, Ui.LightGold, 22);
            }
            Ui.Center(panel, "Chơi thử không lưu. Tài khoản và vườn khách giữ nguyên.", 30, 535, 1020, 48, 21, Ui.Teal, true);
        }

        void OpenGuide()
        {
            if (busy || guide) return;
            guide = true;
            Guide.Show(overlay, CloseGuide);
        }

        void CloseGuide() { Ui.Clear(overlay); guide = false; }

        void Form(bool register)
        {
            if (busy) return;
            if (isForm && account) lastName = account.text;
            isForm = true;
            registering = register;
            Clear();
            float top = register ? 64 : 116;
            int height = register ? 772 : 668;
            var card = Ui.Frame(content, "Account", 78, top, 538, height);
            Ui.Center(card, register ? "Tạo tài khoản" : "Đăng nhập", 20, 39, 498, 65, 46, Ui.LightGold, true, true);
            Ui.Center(card, "Vườn và tài khoản được lưu trên máy này.", 16, 110, 506, 34, 19, Ui.Pale);
            Ui.Divider(card, 44, 164, 450);
            Ui.Label(card, "Tài khoản", 46, 185, 442, 31, 20, Ui.Cream, true);
            account = Ui.Field(card, "Username", "Chữ không dấu, số hoặc dấu gạch dưới", 46, 223, 446, false);
            account.text = lastName;
            Ui.Label(card, "Mật khẩu", 46, 291, 446, 31, 20, Ui.Cream, true);
            password = Ui.Field(card, "Password", "Từ 8 đến 64 ký tự", 46, 328, 446, true);
            confirmation = null;
            int shift = register ? 104 : 0;
            if (register)
            {
                Ui.Label(card, "Nhập lại mật khẩu", 46, 396, 446, 31, 20, Ui.Cream, true);
                confirmation = Ui.Field(card, "Confirm", "Nhập lại mật khẩu", 46, 432, 446, true);
            }
            status = Ui.Center(card, "", 28, 390 + shift, 482, 61, 18, Ui.LightGold, true);
            Ui.Button(card, "Submit", register ? "Đăng ký và vào vườn" : "Vào vườn", 46, 465 + shift, 446, 66,
                Submit, Ui.LightGold, Ui.Deep, 24);
            Ui.Button(card, "Switch", register ? "Đã có tài khoản?  Đăng nhập" : "Chưa có tài khoản?  Đăng ký", 46, 548 + shift,
                446, 45, () => Form(!register), Ui.Teal, Ui.Cream, 19);
            Ui.Button(card, "Back", "Quay lại", 190, 606 + shift, 158, 39, ShowHome, Ui.Deep, Ui.Pale, 18);
            account.ActivateInputField();
        }

        void Guest()
        {
            if (busy) return;
            try { session.Open(LocalStore.Guest); session.Enter(); }
            catch (Exception ex) { Report(ex); }
        }

        async void Submit()
        {
            if (busy || !isForm || session.Loading) return;
            string name = account.text, secret = password.text;
            if (registering && secret != confirmation.text)
            {
                status.text = "Hai mật khẩu chưa khớp.";
                confirmation.ActivateInputField();
                return;
            }
            busy = true;
            var layer = content.gameObject.AddComponent<CanvasGroup>();
            layer.interactable = false;
            status.text = registering ? "Đang tạo vườn..." : "Đang đăng nhập...";
            bool register = registering, refused = false;
            LocalStore store = session.Store;
            try
            {
                var display = await Task.Run(() => store.Authenticate(name, secret, register));
                if (!this) return;
                password.text = "";
                if (confirmation) confirmation.text = "";
                session.Open(display);
                session.Enter();
            }
            catch (Exception ex) { if (this) Report(ex); refused = true; }
            finally
            {
                if (this)
                {
                    busy = false;
                    layer.interactable = true;
                    Destroy(layer);
                    if (refused && !register) RetryPassword();
                }
            }
        }

        void RetryPassword()
        {
            password.text = "";
            password.ActivateInputField();
        }

        void Report(Exception ex)
        {
            status.text = ex is ProfileException ? ex.Message : "Chưa mở được hồ sơ. Hãy kiểm tra quyền ghi dữ liệu.";
            if (!(ex is ProfileException)) Debug.LogWarning("Profile: " + ex.GetType().Name);
        }

        void Update()
        {
            if (!session || session.Loading || busy) return;
            if (guide)
            {
                if (Controls.Down(KeyCode.Escape) || Controls.Down(KeyCode.H)) CloseGuide();
                return;
            }
            if (!isForm)
            {
                if (Controls.Down(KeyCode.H)) OpenGuide();
                return;
            }
            if (Controls.Down(KeyCode.Escape)) { ShowHome(); return; }
            if (Controls.Down(KeyCode.Tab))
            {
                var current = EventSystem.current.currentSelectedGameObject;
                var next = current == account.gameObject ? password :
                    current == password.gameObject && confirmation ? confirmation : account;
                next.ActivateInputField();
            }
            if (Controls.Down(KeyCode.Return) || Controls.Down(KeyCode.KeypadEnter)) Submit();
        }
    }
}
