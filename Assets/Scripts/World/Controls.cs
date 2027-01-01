using UnityEngine;

namespace CelestialFarm
{
    // All keyboard reads go through here, so PlayMode tests press the same keys as a player.
    public static class Controls
    {
#if UNITY_EDITOR || CELESTIAL_CAPTURE
        public static KeyCode TestKey { get; set; }
        public static Vector2 TestMove { get; set; }
        public static Vector2? TestPointer { get; set; }
        public static bool FireAssist { get; set; }
#endif
        public static Vector2 Move
        {
            get
            {
#if UNITY_EDITOR
                if (TestMove != Vector2.zero) return TestMove;
#endif
                return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            }
        }

        public static Vector2 Pointer
        {
            get
            {
#if UNITY_EDITOR || CELESTIAL_CAPTURE
                if (TestPointer.HasValue) return TestPointer.Value;
#endif
                return Input.mousePosition;
            }
        }

        public static bool AnyKey(bool justPressed)
        {
#if UNITY_EDITOR || CELESTIAL_CAPTURE
            if (TestKey != KeyCode.None) return true;
#endif
            return justPressed ? Input.anyKeyDown : Input.anyKey;
        }

        public static bool Down(KeyCode key)
        {
#if UNITY_EDITOR || CELESTIAL_CAPTURE
            if (TestKey != KeyCode.None && TestKey == key) return true;
#endif
            return Input.GetKeyDown(key);
        }
    }
}
