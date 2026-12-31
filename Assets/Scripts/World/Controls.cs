using UnityEngine;

namespace CelestialFarm
{
    // All keyboard reads go through here, so PlayMode tests press the same keys as a player.
    public static class Controls
    {
#if UNITY_EDITOR
        public static KeyCode TestKey { get; set; }
        public static Vector2 TestMove { get; set; }
#endif

#if UNITY_EDITOR || CELESTIAL_CAPTURE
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

        public static bool Down(KeyCode key)
        {
#if UNITY_EDITOR
            if (TestKey != KeyCode.None && TestKey == key) return true;
#endif
            return Input.GetKeyDown(key);
        }
    }
}
