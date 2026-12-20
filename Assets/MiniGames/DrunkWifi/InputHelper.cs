using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MiniGames.DrunkWifi
{
    // قراءة الإصبع / الماوس: بتشتغل مع نظام الإدخال القديم والجديد
    public static class InputHelper
    {
        public static bool PointerHeld(out Vector2 screenPos)
        {
            screenPos = default;
#if ENABLE_INPUT_SYSTEM
            var ts = Touchscreen.current;
            if (ts != null && ts.primaryTouch.press.isPressed)
            {
                screenPos = ts.primaryTouch.position.ReadValue();
                return true;
            }
            var m = Mouse.current;
            if (m != null && m.leftButton.isPressed)
            {
                screenPos = m.position.ReadValue();
                return true;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount > 0) { screenPos = Input.GetTouch(0).position; return true; }
            if (Input.GetMouseButton(0)) { screenPos = Input.mousePosition; return true; }
#endif
            return false;
        }

        public static bool StartPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && (k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space);
#else
            return false;
#endif
        }
    }
}
