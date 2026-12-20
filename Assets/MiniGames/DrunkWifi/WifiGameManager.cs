using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace MiniGames.DrunkWifi
{
    // =============================================================
    //  ميني غيم: Drunk Wi-Fi
    //  اسحب المؤشر (مكعب) للهدف بالنص، وثبّته 3 ثواني خلال 10 ثواني.
    //  المؤشر بيتأخر، بينجرف، بيرجف، وفي دفشة بتحاول تطلّعه من الهدف.
    //  النتيجة: نسبة الإشارة 0..100 (100 = Connected)
    // =============================================================
    public class WifiGameManager : MonoBehaviour
    {
        [Header("Rules - القواعد")]
        public float timeLimit    = 10f;
        public float holdDuration = 3f;
        public float winRadius    = 0.4f;
        public float decayRate    = 0.5f;   // سرعة نزول التقدّم لما تطلع من الهدف
        public float spawnMin     = 3.3f;
        public float spawnMax     = 4.8f;

        [Header("Drunk movement - الحركة")]
        public DrunkSettings drunk = new DrunkSettings();

        [Header("Visuals - الأشكال (اختياري)")]
        [Tooltip("حط Prefab أيقونة الواي فاي تبعك. إذا فاضي بيطلع مكعب")]
        public GameObject playerVisualPrefab;
        [Tooltip("حط Prefab الهدف. إذا فاضي بيطلع دائرة مسطّحة")]
        public GameObject targetVisualPrefab;
        public float playerSize = 0.5f;
        public Color playerLit    = new Color(1f, 0.70f, 0.22f);
        public Color playerDim    = new Color(0.36f, 0.27f, 0.14f);
        public Color targetColor  = new Color(0.30f, 0.33f, 0.40f);
        public Color activeColor  = new Color(0.24f, 0.86f, 0.52f);
        public bool  showProgressRing = true;
        public float ringRadius   = 1.56f;
        [Range(8, 96)] public int ringSegments = 48;

        [Header("Sprites - صور (اختياري)")]
        [Tooltip("صورة المؤشر (الإيد مع الموبايل). إذا فاضي بيطلع المكعب أو الـ Prefab")]
        public Sprite playerSprite;
        [Tooltip("ارتفاع صورة المؤشر بوحدات العالم")]
        public float playerSpriteHeight = 2.3f;
        [Tooltip("صورة الخلفية (السما). بتتمدد لتغطي الشاشة")]
        public Sprite backgroundSprite;

        [Header("Scene - المشهد")]
        public bool  setupCamera = true;
        public float cameraSize  = 9.6f;
        public Color backgroundColor = new Color(0.07f, 0.08f, 0.11f);

        [Header("Flow - التشغيل")]
        public bool startOnAwake = false;
        public bool useBuiltInUI = true;
        [Tooltip("false = محاولة وحدة بس (ما بيطلع زر TRY AGAIN / PLAY AGAIN)")]
        public bool allowRetry = true;

        [Header("Return - الرجوع للعبة الأساسية")]
        public bool  autoReturn      = false;
        public float autoReturnDelay = 2.5f;

        [Header("Events - الأحداث")]
        public UnityEvent        onGameStarted;
        public UnityEvent<float> onProgressChanged;   // 0..1
        public UnityEvent        onWon;
        public UnityEvent        onLost;
        public UnityEvent<int>   onGameFinished;      // 0..100

        // ---- قيم بتقدر تقراها من واجهتك ----
        public enum State { Ready, Playing, Won, Lost }
        public State   CurrentState { get; private set; } = State.Ready;
        public float   TimeLeft     { get; private set; }
        public float   RoundTime    { get; private set; }
        public float   Progress     { get; private set; }
        public int     Slips        { get; private set; }
        public bool    IsInside     { get; private set; }
        public float   Distance     { get; private set; } = 999f;
        public bool    IsDragging   => mover != null && mover.Dragging;
        public Vector2 PlayerPosition => mover != null ? mover.Position : Vector2.zero;
        public float   Strength     => CurrentState == State.Won ? 1f : 1f - Mathf.Clamp01((Distance - winRadius) / 4.2f);
        public int     Score        => Mathf.RoundToInt(Progress * 100f);
        // زر START دايماً، و TRY AGAIN / PLAY AGAIN بس إذا allowRetry
        bool CanStart => CurrentState == State.Ready || allowRetry;

        Camera cam;
        DrunkMover mover;
        float hold;
        bool wasInside, waitRelease;
        float halfW = 5f, halfH = 7.2f;
        float finishedAt;
        float lastProgressSent = -1f;

        Transform playerRoot;
        GameObject playerShape, targetShape;
        SpriteRenderer playerSpriteRenderer, backgroundRenderer;
        GameObject[] ring;

        // ---------- بناء المشهد ----------
        void Awake()
        {
            if (setupCamera) SetupCamera();
            cam = Camera.main;
            BuildVisuals();
            mover = new DrunkMover(this);
            UpdatePlayfield();
            StartRound(false);
        }

        void Start()
        {
            if (startOnAwake) StartRound(true);
        }

        void SetupCamera()
        {
            var c = Camera.main;
            if (c == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                c = go.AddComponent<Camera>();
                SceneManager.MoveGameObjectToScene(go, gameObject.scene);
            }
            c.orthographic = true;
            c.orthographicSize = cameraSize;
            c.transform.SetPositionAndRotation(transform.position + new Vector3(0, 0, -10), Quaternion.identity);
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = backgroundColor;
        }

        void BuildVisuals()
        {
            // الهدف: دائرة مسطّحة (أسطوانة مقلوبة باتجاه الكاميرا)
            targetShape = Visuals.Create(targetVisualPrefab, PrimitiveType.Cylinder, targetColor,
                new Vector3(winRadius * 2f, 0.02f, winRadius * 2f), transform, new Vector3(0, 0, 0.5f), "Target");
            if (targetVisualPrefab == null) targetShape.transform.localRotation = Quaternion.Euler(90f, 0, 0);

            // نقطة المركز
            Visuals.Create(null, PrimitiveType.Sphere, new Color(0.6f, 0.6f, 0.65f),
                Vector3.one * 0.1f, transform, new Vector3(0, 0, 0.3f), "CenterDot");

            // حلقة التقدّم: مكعبات صغيرة بتبلّش من فوق وبتمشي مع عقارب الساعة
            if (showProgressRing)
            {
                ring = new GameObject[ringSegments];
                var ringRoot = new GameObject("ProgressRing").transform;
                ringRoot.SetParent(transform, false);
                for (int i = 0; i < ringSegments; i++)
                {
                    float deg = 90f - i * 360f / ringSegments;
                    float a = deg * Mathf.Deg2Rad;
                    var seg = Visuals.Create(null, PrimitiveType.Cube, new Color(0.18f, 0.2f, 0.25f),
                        new Vector3(0.12f, 0.12f, 0.05f), ringRoot,
                        new Vector3(Mathf.Cos(a) * ringRadius, Mathf.Sin(a) * ringRadius, 0.45f), "Seg" + i);
                    seg.transform.localRotation = Quaternion.Euler(0, 0, deg);
                    ring[i] = seg;
                }
            }

            // اللاعب (المؤشر)
            playerRoot = new GameObject("Player").transform;
            playerRoot.SetParent(transform, false);
            if (playerSprite != null)
            {
                playerShape = new GameObject("PlayerVisual");
                playerShape.transform.SetParent(playerRoot, false);
                playerSpriteRenderer = playerShape.AddComponent<SpriteRenderer>();
                playerSpriteRenderer.sprite = playerSprite;
                playerSpriteRenderer.sortingOrder = 10;
                float h = playerSprite.bounds.size.y;
                if (h > 0f) playerShape.transform.localScale = Vector3.one * (playerSpriteHeight / h);
            }
            else
            {
                playerShape = Visuals.Create(playerVisualPrefab, PrimitiveType.Cube, playerLit,
                    Vector3.one * playerSize, playerRoot, Vector3.zero, "PlayerVisual");
            }

            if (backgroundSprite != null)
            {
                backgroundRenderer = new GameObject("Background").AddComponent<SpriteRenderer>();
                backgroundRenderer.transform.SetParent(transform, false);
                backgroundRenderer.transform.localPosition = new Vector3(0f, 0f, 5f);
                backgroundRenderer.sprite = backgroundSprite;
                backgroundRenderer.sortingOrder = -100;
            }
        }

        // الخلفية بتغطي كل الشاشة مهما كانت نسبتها
        void FitBackground()
        {
            if (backgroundRenderer == null || cam == null) return;
            Vector2 size = backgroundSprite.bounds.size;
            if (size.x <= 0f || size.y <= 0f) return;
            float viewH = cam.orthographicSize * 2f;
            float viewW = viewH * cam.aspect;
            float s = Mathf.Max(viewW / size.x, viewH / size.y);
            backgroundRenderer.transform.localScale = new Vector3(s, s, 1f);
        }

        // حجم ساحة اللعب من الكاميرا (نفس هوامش نسخة الـ HTML)
        void UpdatePlayfield()
        {
            if (cam == null) return;
            halfW = cam.orthographicSize * cam.aspect - 0.4f;
            halfH = cam.orthographicSize - 2.4f;
            FitBackground();
        }

        public Vector2 Half(float pad) => new Vector2(Mathf.Max(0.1f, halfW - pad), Mathf.Max(0.1f, halfH - pad));

        Vector2 ScreenToLocal(Vector2 screen)
        {
            if (cam == null) return Vector2.zero;
            float depth = Mathf.Abs(cam.transform.position.z - transform.position.z);
            Vector3 w = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, depth));
            Vector3 local = w - transform.position;
            return new Vector2(local.x, local.y);
        }

        // ---------- بداية جولة (نادِ عليها من لعبتك) ----------
        public void StartGame() => StartRound(true);

        void StartRound(bool begin)
        {
            CancelInvoke(nameof(ReturnToHost));
            CurrentState = begin ? State.Playing : State.Ready;
            TimeLeft = timeLimit;
            RoundTime = 0f;
            hold = 0f;
            Slips = 0;
            wasInside = false;
            IsInside = false;
            Progress = 0f;
            waitRelease = true;   // الإصبع اللي كبس START لازم يترك أول
            lastProgressSent = -1f;

            Vector2 hx = Half(drunk.edgePadding + 0.4f);
            float a = Random.Range(0f, Mathf.PI * 2f);
            float d = Random.Range(spawnMin, spawnMax);
            Vector2 sp = new Vector2(Mathf.Clamp(Mathf.Cos(a) * d, -hx.x, hx.x),
                                     Mathf.Clamp(Mathf.Sin(a) * d, -hx.y, hx.y));
            if (sp.magnitude < winRadius * 3f) sp = new Vector2(0, -spawnMin);

            mover.ResetTo(sp);
            mover.InputEnabled = false;
            Distance = sp.magnitude;

            if (begin) onGameStarted?.Invoke();
        }

        // ---------- الحلقة ----------
        void Update()
        {
            UpdatePlayfield();
            float now = Time.time;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);

            bool down = InputHelper.PointerHeld(out Vector2 screen);
            Vector2 pointer = down ? ScreenToLocal(screen) : Vector2.zero;

            mover.ReadInput(now, down, pointer);
            mover.Advance(dt);
            UpdateGame(dt, down);
            UpdateVisuals(now);

            if (CurrentState != State.Playing && useBuiltInUI && CanStart && InputHelper.StartPressed())
                StartRound(true);
        }

        void UpdateGame(float dt, bool down)
        {
            if (CurrentState != State.Playing) return;

            if (waitRelease && !down) { waitRelease = false; mover.InputEnabled = true; }

            RoundTime += dt;
            TimeLeft = Mathf.Max(0f, timeLimit - RoundTime);
            Distance = mover.Position.magnitude;
            IsInside = Distance <= winRadius;

            if (IsInside) hold += dt;
            else
            {
                if (wasInside && hold > 0.05f) Slips++;
                hold = Mathf.Max(0f, hold - dt * decayRate);
            }
            wasInside = IsInside;
            Progress = Mathf.Clamp01(hold / holdDuration);

            if (Mathf.Abs(Progress - lastProgressSent) > 0.001f)
            {
                lastProgressSent = Progress;
                onProgressChanged?.Invoke(Progress);
            }

            if (hold >= holdDuration)
            {
                CurrentState = State.Won;
                Progress = 1f;
                mover.Lock(Vector2.zero);       // بيرجع للنص ويثبت
                Finish(true);
            }
            else if (TimeLeft <= 0f)
            {
                CurrentState = State.Lost;
                mover.Lock(mover.Position);     // بيوقف مكانه
                Finish(false);
            }
        }

        void Finish(bool won)
        {
            finishedAt = Time.time;
            if (won) onWon?.Invoke(); else onLost?.Invoke();
            onGameFinished?.Invoke(Score);
            if (autoReturn) Invoke(nameof(ReturnToHost), autoReturnDelay);
        }

        // ---- الرجوع للعبة الأساسية مع النتيجة (0..100) ----
        public void ReturnToHost()
        {
            CancelInvoke(nameof(ReturnToHost));
            MiniGameLoader.Finish(Score);
        }

        void UpdateVisuals(float now)
        {
            Vector2 p = mover.Position;
            playerRoot.localPosition = new Vector3(p.x, p.y, -0.5f);

            if (playerSpriteRenderer != null)
                playerSpriteRenderer.color = Color.Lerp(new Color(0.55f, 0.55f, 0.55f), Color.white, Strength);
            else if (playerVisualPrefab == null)
                Visuals.SetColor(playerShape, Color.Lerp(playerDim, playerLit, Strength));

            if (targetVisualPrefab == null)
            {
                float pulse = IsInside && CurrentState == State.Playing ? 0.75f + 0.25f * Mathf.Sin(now * 18f) : 0f;
                Color tc = CurrentState == State.Won ? activeColor : Color.Lerp(targetColor, activeColor, pulse);
                Visuals.SetColor(targetShape, tc);
            }

            if (ring != null)
            {
                int lit = Mathf.RoundToInt(Progress * ring.Length);
                Color off = new Color(0.18f, 0.2f, 0.25f);
                for (int i = 0; i < ring.Length; i++)
                    Visuals.SetColor(ring[i], i < lit ? activeColor : off);
            }
        }

        // ---------- واجهة بسيطة للتجربة (بتلغيها بـ useBuiltInUI = false) ----------
        GUIStyle titleSt, softSt, statusSt, bigSt, infoSt, btnSt;
        Texture2D shade;

        static Texture2D Tex(Color c) { var t = new Texture2D(1, 1); t.SetPixel(0, 0, c); t.Apply(); return t; }

        GUIStyle Label(int size, Color color, bool bold)
        {
            var s = new GUIStyle(GUI.skin.label) { fontSize = size, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            s.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            s.normal.textColor = color;
            return s;
        }

        void OnGUI()
        {
            if (!useBuiltInUI) return;

            Color text = new Color(0.95f, 0.96f, 0.98f), soft = new Color(0.62f, 0.66f, 0.74f);
            Color green = activeColor, red = new Color(1f, 0.44f, 0.35f);
            if (titleSt == null)
            {
                titleSt = Label(72, text, true);
                softSt  = Label(34, soft, false);
                statusSt = Label(54, text, true);
                bigSt   = Label(110, text, true);
                infoSt  = Label(44, text, false);
                btnSt   = new GUIStyle(GUI.skin.button) { fontSize = 56, fontStyle = FontStyle.Bold };
                btnSt.normal.textColor = btnSt.hover.textColor = btnSt.active.textColor = new Color(0.07f, 0.08f, 0.11f);
                shade = Tex(new Color(0, 0, 0, 0.45f));
            }

            // نفس قياس نسخة الـ HTML (شاشة مرجعية 1080×1920)
            float S = Mathf.Sqrt((Screen.width / 1080f) * (Screen.height / 1920f));
            GUI.matrix = Matrix4x4.Scale(new Vector3(S, S, 1f));
            float LW = Screen.width / S, LH = Screen.height / S, cx = LW / 2f;

            Rect Row(float y, float h) => new Rect(30f, y - h / 2f, LW - 60f, h);

            GUI.Label(Row(90f, 100f), "DRUNK WI-FI", titleSt);
            GUI.Label(Row(170f, 100f), $"Press START, then hold the signal on target for {holdDuration:0}s within {timeLimit:0}s.", softSt);

            if (CurrentState == State.Playing)
            {
                string st = "Drag to steer";
                int pct = Mathf.RoundToInt(Progress * 100f);
                if (IsInside) st = "HOLD STEADY  " + pct + "%";
                else if (hold > 0f) st = "Signal fading  " + pct + "%";
                else if (IsDragging) st = Distance < winRadius * 3f ? "Almost there..." : "Find the signal";
                GUI.Label(Row(LH - 170f, 80f), st, statusSt);

                bool low = TimeLeft <= 3f;
                softSt.normal.textColor = low ? red : soft;
                GUI.Label(Row(LH - 95f, 60f), $"Time left {TimeLeft:0.0}s     Slips {Slips}", softSt);
                softSt.normal.textColor = soft;
                return;
            }

            GUI.DrawTexture(new Rect(0, 0, LW, LH), shade);
            float pulse = 1f + 0.06f * Mathf.Sin((Time.time - finishedAt) * 6f);
            string label;

            if (CurrentState == State.Won)
            {
                bigSt.normal.textColor = green;
                bigSt.fontSize = Mathf.RoundToInt(110 * pulse);
                GUI.Label(Row(LH / 2f - 420f, 160f), "CONNECTED!", bigSt);
                GUI.Label(Row(LH / 2f + 320f, 70f), $"Time  {RoundTime:0.0}s     Slips  {Slips}", infoSt);
                label = "PLAY AGAIN";
            }
            else if (CurrentState == State.Lost)
            {
                bigSt.normal.textColor = red;
                bigSt.fontSize = Mathf.RoundToInt(110 * pulse);
                GUI.Label(Row(LH / 2f - 420f, 160f), "SIGNAL LOST", bigSt);
                GUI.Label(Row(LH / 2f + 320f, 70f), $"Out of time  ·  {Score}% connected", infoSt);
                label = "TRY AGAIN";
            }
            else
            {
                bigSt.normal.textColor = text;
                bigSt.fontSize = 110;
                GUI.Label(Row(LH / 2f - 420f, 160f), "READY?", bigSt);
                GUI.Label(Row(LH / 2f + 320f, 70f), $"Fill the signal within {timeLimit:0} seconds", infoSt);
                label = "START";
            }

            const float bw = 520f, bh = 130f;
            float by = LH / 2f + 400f;
            if (CanStart && GUI.Button(new Rect(cx - bw / 2f, by, bw, bh), label, btnSt)) StartRound(true);

            bool canGoBack = (CurrentState == State.Won || CurrentState == State.Lost) && MiniGameLoader.IsRunning;
            if (canGoBack && GUI.Button(new Rect(cx - bw / 2f, by + bh + 30f, bw, bh), "BACK", btnSt))
                ReturnToHost();
        }
    }
}
