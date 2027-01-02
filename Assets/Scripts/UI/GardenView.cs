using UnityEngine;

namespace CelestialFarm
{
    // Presentation only. Walking, the garden clock, crops and the regular save keep running.
    public sealed partial class GardenHud
    {
        enum ViewMode { Playing, Idle, Manual }
        const float IdleSeconds = 60, CalmSeconds = 20;
        const string AutoKey = "hideIdleHud";
        ViewMode view;
        CanvasGroup visibility;
        Vector2 pointer;
        float idle;
        bool autoHide = true;
        public bool Hidden => view != ViewMode.Playing;
        public bool AutoHide => autoHide;
        // Somebody who only watches the garden is left in peace: no new monster comes until the next input.
        public bool Calm => Hidden || idle >= CalmSeconds;
        bool Danger => state.HasFoes || state.journey.Trial || state.journey.raid != RaidPhase.None;

        public void ToggleAutoHide()
        {
            autoHide = !autoHide;
            PlayerPrefs.SetInt(AutoKey, autoHide ? 1 : 0);
            PlayerPrefs.Save();
            idle = 0;
        }

        void SetDrawer(RectTransform panel)
        {
            if (drawer) drawer.gameObject.SetActive(false);
            drawer = panel;
            if (drawer) drawer.gameObject.SetActive(true);
        }

        void Toggle(RectTransform panel)
        {
            SetDrawer(drawer == panel ? null : panel);
            Draw();
        }

        void CloseDrawer() { SetDrawer(null); Draw(); }
        void ToggleMenu() => Toggle(menu.Panel);
        void ToggleMap()
        {
            if (game.Away) Toast("Tế đàn nằm trên biển mây, không có trên bản đồ của cốc.");
            else Toggle(mapPanel);
        }
        void TogglePowers()
        {
            if (powers.Available) Toggle(powers.Panel);
            else Toast("Lập trận công kích hoặc học thần thông để mở hàng phép.");
        }

        // A click beside the menu dismisses it without planting anything underneath.
        public bool DismissMenu()
        {
            if (drawer != menu.Panel) return false;
            CloseDrawer();
            return true;
        }

        public void DialogChanged()
        {
            SetDrawer(null);
            SetView(ViewMode.Playing);
            visibility.alpha = 1;
            HideToast();
        }

        void SetView(ViewMode mode)
        {
            idle = 0;
            view = mode;
            if (Hidden)
            {
                SetDrawer(null);
                HideToast();
                visibility.blocksRaycasts = false;
            }
            else
            {
                visibility.gameObject.SetActive(true);
                nextDraw = 0;
            }
        }

        void FadeView()
        {
            if (!visibility.gameObject.activeSelf) return;
            visibility.alpha = Mathf.MoveTowards(visibility.alpha, Hidden ? 0 : 1, Time.unscaledDeltaTime * 5);
            if (Hidden && visibility.alpha == 0) visibility.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            // Wait until the input module has processed the wake-up click before enabling buttons.
            if (!Hidden && !visibility.blocksRaycasts) visibility.blocksRaycasts = true;
        }

        static bool MovementKey() => Controls.Down(KeyCode.W) || Controls.Down(KeyCode.A) ||
            Controls.Down(KeyCode.S) || Controls.Down(KeyCode.D) || Controls.Down(KeyCode.LeftArrow) ||
            Controls.Down(KeyCode.RightArrow) || Controls.Down(KeyCode.UpArrow) || Controls.Down(KeyCode.DownArrow);

        // Called before shortcuts and world clicks, only while a garden is in play.
        public bool HandleInput(float unscaledSeconds)
        {
            if (game.Paused) return false;
            if (Controls.Down(KeyCode.F9))
            {
                SetView(Hidden ? ViewMode.Playing : ViewMode.Manual);
                return true;
            }
            Vector2 now = Controls.Pointer;
            bool moved = now != pointer;
            pointer = now;
            bool wheel = Input.mouseScrollDelta.sqrMagnitude > 0;
            bool active = moved || wheel || Controls.AnyKey(false) || Controls.Move.sqrMagnitude > .01f || game.player.WalkingTo;
            if (Hidden)
            {
                bool click = Controls.Down(KeyCode.Mouse0) || Controls.Down(KeyCode.Mouse1) || Controls.Down(KeyCode.Mouse2);
                // Manual view allows a walk with the camera. Idle view wakes on any input.
                if (view == ViewMode.Idle ? active : click || wheel || Controls.AnyKey(true) && !MovementKey())
                {
                    SetView(ViewMode.Playing);
                    if (click || wheel || Controls.Down(KeyCode.Escape)) return true;
                }
            }
            else
            {
                // In a fight the health has to stay in sight.
                idle = active || Danger ? 0 : idle + unscaledSeconds;
                if (autoHide && idle >= IdleSeconds) SetView(ViewMode.Idle);
            }
            if (Controls.Down(KeyCode.Tab)) ToggleMenu();
            else if (Controls.Down(KeyCode.F2)) ToggleMap();
            else if (Controls.Down(KeyCode.P)) TogglePowers();
            else if (drawer && Controls.Down(KeyCode.Escape)) CloseDrawer();
            else return false;
            return true;
        }
    }
}
