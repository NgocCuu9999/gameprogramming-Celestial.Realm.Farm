#if UNITY_STANDALONE_WIN && !UNITY_EDITOR && !CELESTIAL_CAPTURE
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CelestialFarm
{
    // Small print cannot be read in a tiny window. It grows back to a readable size as soon as its edge is let go,
    // and its upper left corner stays where it is.
    public sealed class WindowGuard : MonoBehaviour
    {
        // Half and quarter of a Full HD screen are both larger than this.
        const int LeastWidth = 800, LeastHeight = 480;
        const uint KeepPlace = 0x2, KeepOrder = 0x4, KeepFocus = 0x10;

        struct Edges { public int left, top, right, bottom; }

        [DllImport("user32.dll")] static extern IntPtr GetActiveWindow();
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr window, out Edges edges);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

        Vector2Int size;
        float steady;

        // The game goes on while an edge is dragged. Either button may be the main one.
        static bool Held => GetAsyncKeyState(1) < 0 || GetAsyncKeyState(2) < 0;

        void Update()
        {
            var now = new Vector2Int(Screen.width, Screen.height);
            steady = now == size && !Screen.fullScreen ? steady + Time.unscaledDeltaTime : 0;
            size = now;
            int wider = Mathf.Max(0, LeastWidth - now.x), higher = Mathf.Max(0, LeastHeight - now.y);
            if (steady < .15f || wider + higher == 0 || Held) return;
            steady = 0;
            var window = GetActiveWindow();
            if (window == IntPtr.Zero || !GetWindowRect(window, out var edges)) return;
            SetWindowPos(window, IntPtr.Zero, 0, 0, edges.right - edges.left + wider, edges.bottom - edges.top + higher, KeepPlace | KeepOrder | KeepFocus);
        }
    }
}
#endif
