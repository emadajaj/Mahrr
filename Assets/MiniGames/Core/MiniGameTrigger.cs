using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MiniGames
{
    // حطّه على أي شي بعالم لعبتك (فيه Collider مع Is Trigger)
    // لما الكريكتر (Tag = Player) يوقف جنبه ويكبس E، بتنفتح الميني غيم
    // بيشتغل مع 2D و 3D. وفيك كمان تنادي Open() من زر بالواجهة.
    public class MiniGameTrigger : MonoBehaviour
    {
        public string miniGameScene   = "CementCatch";
        public string playerTag       = "Player";
        public bool   requireKeyPress = true;   // false = بتنفتح أول ما يدخل
        public bool   keepWorld       = true;   // ارجع لنفس المكان بعد ما تخلص
        public string prompt          = "Press E to play";

        bool inside;

        void OnTriggerEnter(Collider other)     { if (other.CompareTag(playerTag)) Enter(); }
        void OnTriggerExit(Collider other)      { if (other.CompareTag(playerTag)) inside = false; }
        void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag(playerTag)) Enter(); }
        void OnTriggerExit2D(Collider2D other)  { if (other.CompareTag(playerTag)) inside = false; }
        void OnDisable()                        { inside = false; }

        void Enter()
        {
            inside = true;
            if (!requireKeyPress) Open();
        }

        void Update()
        {
            if (inside && requireKeyPress && InteractPressed()) Open();
        }

        public void Open()
        {
            inside = false;
            MiniGameLoader.Open(miniGameScene, keepWorld);
        }

        static bool InteractPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && k.eKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.E);
#else
            return false;
#endif
        }

        void OnGUI()
        {
            if (!inside || !requireKeyPress || MiniGameLoader.IsRunning) return;
            var st = new GUIStyle(GUI.skin.box) { fontSize = 22, alignment = TextAnchor.MiddleCenter };
            GUI.Box(new Rect(Screen.width / 2f - 150f, Screen.height - 90f, 300f, 50f), prompt, st);
        }
    }
}
