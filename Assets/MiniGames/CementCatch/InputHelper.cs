using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MiniGames.CementCatch
{
    // قراءة التحكم: بتشتغل مع نظام الإدخال القديم والجديد
    // كيبورد: الأسهم أو A / D  —  لمس/ماوس: اضغط نص الشاشة اليسار أو اليمين
    // إذا عندك نظام تحكم خاص بلعبتك، بدّل جسم Horizontal() بس
    public static class InputHelper
    {
        public static float Horizontal()
        {
            float h = 0f;
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.leftArrowKey.isPressed  || k.aKey.isPressed) h -= 1f;
                if (k.rightArrowKey.isPressed || k.dKey.isPressed) h += 1f;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKey(KeyCode.LeftArrow)  || Input.GetKey(KeyCode.A)) h -= 1f;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) h += 1f;
#endif
            if (h == 0f && PointerHeld(out Vector2 p))
                h = p.x < Screen.width * 0.5f ? -1f : 1f;
            return h;
        }

        public static bool PointerHeld(out Vector2 pos)
        {
            pos = default;
#if ENABLE_INPUT_SYSTEM
            var ts = Touchscreen.current;
            if (ts != null && ts.primaryTouch.press.isPressed)
            {
                pos = ts.primaryTouch.position.ReadValue();
                return true;
            }
            var m = Mouse.current;
            if (m != null && m.leftButton.isPressed)
            {
                pos = m.position.ReadValue();
                return true;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.touchCount > 0) { pos = Input.GetTouch(0).position; return true; }
            if (Input.GetMouseButton(0)) { pos = Input.mousePosition; return true; }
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
