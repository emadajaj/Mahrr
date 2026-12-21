using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace MiniGames.Boat
{
    // =============================================================
    //  ميني غيم: البلم
    //  المؤشر بيمشي يمين ويسار. اكبس لما يكون بالمنطقة الصفرا.
    //  كل ثبتة: الأصفر بيصغر والمؤشر بيسرع. كل غلطة: بتوقف شوي (بيروح وقت).
    //  5 ثبتات أو 8 ثواني بالكتير. كل ما ثبّت أكتر، سنين البحر بتقل.
    //  النتيجة: عدد الثبتات 0..5
    // =============================================================
    public class BoatGameManager : MonoBehaviour
    {
        [Header("Balance - أرقام التوازن (نفس اللعبة)")]
        [Range(0.05f, 1f)] public float zoneWidth = 0.32f;   // عرض الأصفر بالبداية (من عرض الشريط)
        [Range(0.3f, 1f)]  public float zoneShrink = 0.78f;  // كل ثبتة بتضرب العرض بهالرقم
        public float pointerSpeed  = 0.8f;                   // عرض الشريط بالثانية
        public float speedUp       = 1.15f;                  // كل كبسة (صح أو غلط) بتسرّع
        public int   hitsToWin     = 5;
        public float maxTime       = 8f;
        public float missPenalty   = 0.7f;                   // وقت الوقعة بعد الغلطة
        [Tooltip("السنين حسب عدد الثبتات: [0 ثبتات, 1, 2, 3, 4, 5]")]
        public float[] years = { 3f, 2.5f, 2f, 1.5f, 1f, 0.5f };
        public int   goodResultHits = 4;                     // من كم ثبتة بتعتبر نتيجة منيحة
        [Tooltip("عدد الغلطات اللي بتوقّعك بالبحر وبتغرق (0 = ما في غرق)")]
        public int   maxMisses     = 3;

        [Header("Visuals - الأشكال (اختياري)")]
        public GameObject boatPrefab;
        public GameObject playerPrefab;
        public GameObject passengerPrefab;
        public Color boatColor   = new Color(0.95f, 0.44f, 0.18f);
        public Color playerColor = new Color(0.18f, 0.5f, 0.75f);
        public Color seaColor    = new Color(0.07f, 0.23f, 0.34f);
        public Color zoneColor   = new Color(1f, 0.78f, 0.22f);

        [Header("Sprites - صور (اختياري، بتحل محل الأشكال)")]
        public Sprite backgroundSprite;              // بتغطي الشاشة (سما، قمر، بحر)
        public Sprite boatSprite;                    // البلم مع الركاب واللاعب
        public float  boatSpriteWidth = 11f;
        public Sprite barSprite;                     // الشريط
        public Sprite zoneSprite;                    // المنطقة الصفرا
        public Sprite pointerSprite;                 // المؤشر
        public Sprite slotEmptySprite;               // مربع فاضي
        public Sprite slotHitSprite;                 // ثبتة (أخضر)
        public Sprite slotMissSprite;                // غلطة (أحمر)
        public float  spriteBarWidth = 8f;

        [Header("Audio (اختياري)")]
        public AudioClip hitClip;    // ثبتة
        public AudioClip missClip;   // غلطة
        public AudioClip goodEndClip;
        public AudioClip badEndClip;

        [Header("Scene - المشهد")]
        public bool  setupCamera = true;
        public float cameraSize  = 5.4f;
        public Color backgroundColor = new Color(0.106f, 0.133f, 0.267f);

        [Header("Start - التشغيل")]
        public bool startOnAwake = false;   // true = بدون شاشة العنوان
        public bool useBuiltInUI = true;
        [Tooltip("false = محاولة وحدة بس (ما بيطلع PLAY AGAIN)")]
        public bool allowRetry = true;

        [Header("Return - الرجوع للعبة الأساسية")]
        public bool  autoReturn      = false;
        public float autoReturnDelay = 3f;

        [Header("Events - الأحداث")]
        public UnityEvent      onGameStarted;
        public UnityEvent<int> onHit;            // عدد الثبتات لهلق
        public UnityEvent<int> onMiss;           // عدد الغلطات لهلق
        public UnityEvent<int> onGameFinished;   // عدد الثبتات النهائي

        // ---- قيم بتقدر تقراها من واجهتك ----
        public enum State { Title, Playing, End }
        public State CurrentState { get; private set; } = State.Title;
        public float Pointer   => pos;          // 0..1
        public float ZoneCenter => zc;          // 0..1
        public float ZoneWidth  => zw;          // 0..1
        public int   Hits   { get; private set; }
        public int   Misses { get; private set; }
        public float Elapsed { get; private set; }
        public float ResultYears { get; private set; }
        public bool  LastTapOk => fxOk;
        public bool  ShowingFeedback => hasFx && fxK < 1f;
        public int   Score => Hits;
        public bool  Drowned { get; private set; }
        // اللي بيرجع للعبة الأساسية: عدد الثبتات، أو -1 إذا غرق
        public int   Result => Drowned ? -1 : Hits;

        // الحالة
        float pos, dir = 1f, spd, zc = 0.5f, zw, pen, acc, clock, shake;
        bool tap, hasFx, fxOk;
        float fxK;
        const float Step = 1f / 120f;

        // الأشكال
        Camera cam;
        Vector3 camBase;
        AudioSource sfx;
        Transform world, boatRoot, barRoot;
        Transform moon;
        GameObject sea, player, barTrack, barZone, barPointer, timeTrack, timeFill;
        GameObject[] waves, dots;
        float halfW, halfH, seaY, barY, barW;

        // نسخة الصور
        SpriteRenderer trackSR, zoneSR, pointerSR;
        SpriteRenderer[] slotSRs;
        readonly System.Collections.Generic.List<bool> taps = new System.Collections.Generic.List<bool>();
        bool SpriteBar => barSprite != null;

        SpriteRenderer NewSprite(string name, Sprite sprite, Transform parent, Vector3 localPos, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        static void FitSprite(SpriteRenderer sr, float x, float y, float w, float h)
        {
            if (sr == null || sr.sprite == null) return;
            Vector2 size = sr.sprite.bounds.size;
            sr.transform.localPosition = new Vector3(x, y, sr.transform.localPosition.z);
            sr.transform.localScale = new Vector3(w / Mathf.Max(0.0001f, size.x), h / Mathf.Max(0.0001f, size.y), 1f);
        }

        // ---------- بناء المشهد ----------
        void Awake()
        {
            if (setupCamera) SetupCamera();
            cam = Camera.main;
            if (cam != null) camBase = cam.transform.position;
            sfx = gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            Build();
            ResetState();
        }

        void Start()
        {
            if (startOnAwake) StartGame();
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

        void Build()
        {
            world = new GameObject("World").transform;
            world.SetParent(transform, false);

            // نجوم + قمر
            var cream = new Color(1f, 0.96f, 0.9f);
            for (int i = 0; i < 40; i++)
            {
                float x = ((i * 137.5f) % 96f) / 10f - 4.8f;
                float y = 1.2f + ((i * 71.3f) % 38f) / 10f;
                Visuals.Create(null, PrimitiveType.Cube, Color.Lerp(backgroundColor, cream, i % 3 == 0 ? 0.6f : 0.35f),
                    Vector3.one * 0.025f, world, new Vector3(x * 1.6f, y, 3f), "Star");
            }
            moon = Visuals.Create(null, PrimitiveType.Sphere, new Color(0.95f, 0.9f, 0.77f),
                Vector3.one * 0.52f, world, new Vector3(3.2f, 3.6f, 2.9f), "Moon").transform;

            // البحر + خطوط موج
            sea = Visuals.Create(null, PrimitiveType.Cube, seaColor, new Vector3(60f, 10f, 1f), world, Vector3.zero, "Sea");
            waves = new GameObject[6];
            for (int r = 0; r < 6; r++)
                waves[r] = Visuals.Create(null, PrimitiveType.Cube,
                    r % 2 == 0 ? new Color(0.11f, 0.31f, 0.43f) : new Color(0.17f, 0.39f, 0.52f),
                    new Vector3(60f, 0.05f, 0.1f), world, Vector3.zero, "Wave" + r);

            if (backgroundSprite != null)
            {
                // الصورة فيها السما والقمر والبحر: منخبّي الأشكال
                foreach (Transform t in world) t.gameObject.SetActive(false);
                var bg = NewSprite("Background", backgroundSprite, world, new Vector3(0, 0, 4f), -100);
                float viewH = cameraSize * 2f, viewW = viewH * 16f / 9f;
                if (cam != null) { viewH = cam.orthographicSize * 2f; viewW = viewH * cam.aspect; }
                Vector2 bs = backgroundSprite.bounds.size;
                float k = Mathf.Max(viewW / bs.x, viewH / bs.y) * 1.08f;   // شوي أكبر مشان هزة الكاميرا
                bg.transform.localScale = new Vector3(k, k, 1f);
            }

            // البلم
            boatRoot = new GameObject("Boat").transform;
            boatRoot.SetParent(transform, false);

            if (boatSprite != null)
            {
                var boat = NewSprite("BoatSprite", boatSprite, boatRoot, Vector3.zero, 5);
                float bw = boatSprite.bounds.size.x;
                if (bw > 0f) boat.transform.localScale = Vector3.one * (boatSpriteWidth / bw);
            }
            else
            {

            Color[] cols =
            {
                new Color(0.35f, 0.44f, 0.69f), new Color(0.24f, 0.54f, 0.35f), new Color(0.89f, 0.63f, 0.24f),
                new Color(0.48f, 0.4f, 0.44f),  new Color(0.77f, 0.24f, 0.27f), new Color(0.34f, 0.44f, 0.54f)
            };
            for (int i = -5; i <= 5; i++)
            {
                if (i == 0) continue;
                Visuals.Create(passengerPrefab, PrimitiveType.Cube, cols[(i + 6) % 6],
                    new Vector3(0.16f, 0.42f, 0.16f), boatRoot, new Vector3(i * 0.22f, 0.2f, 0.1f), "Passenger");
            }
            player = Visuals.Create(playerPrefab, PrimitiveType.Cube, playerColor,
                new Vector3(0.2f, 0.5f, 0.2f), boatRoot, new Vector3(0, 0.24f, 0f), "Player");

            Visuals.Create(boatPrefab, PrimitiveType.Cube, boatColor,
                new Vector3(2.8f, 0.36f, 0.6f), boatRoot, new Vector3(0, -0.02f, -0.2f), "Hull");
            if (boatPrefab == null)
            {
                Visuals.Create(null, PrimitiveType.Cube, new Color(0.79f, 0.33f, 0.12f),
                    new Vector3(2.82f, 0.05f, 0.62f), boatRoot, new Vector3(0, 0.02f, -0.21f), "Stripe");
                Visuals.Create(null, PrimitiveType.Cube, new Color(0.17f, 0.17f, 0.2f),
                    new Vector3(2.36f, 0.08f, 0.5f), boatRoot, new Vector3(0, -0.16f, -0.15f), "Bottom");
            }
            }

            // شريط المؤشر
            barRoot = new GameObject("Bar").transform;
            barRoot.SetParent(transform, false);

            if (SpriteBar)
            {
                trackSR   = NewSprite("Track", barSprite, barRoot, Vector3.zero, 20);
                zoneSR    = NewSprite("Zone", zoneSprite, barRoot, Vector3.zero, 21);
                pointerSR = NewSprite("Pointer", pointerSprite, barRoot, Vector3.zero, 22);
                slotSRs = new SpriteRenderer[Mathf.Max(1, hitsToWin + Mathf.Max(0, maxMisses - 1))];
                for (int k = 0; k < slotSRs.Length; k++)
                    slotSRs[k] = NewSprite("Slot" + k, slotEmptySprite, barRoot, Vector3.zero, 20);
            }
            else
            {
            Visuals.Create(null, PrimitiveType.Cube, new Color(0.16f, 0.09f, 0.15f), Vector3.one, barRoot, new Vector3(0, 0, 0.3f), "Frame");
            barTrack   = Visuals.Create(null, PrimitiveType.Cube, new Color(0.3f, 0.27f, 0.32f), Vector3.one, barRoot, Vector3.zero, "Track");
            barZone    = Visuals.Create(null, PrimitiveType.Cube, zoneColor, Vector3.one, barRoot, Vector3.zero, "Zone");
            barPointer = Visuals.Create(null, PrimitiveType.Cube, cream, Vector3.one, barRoot, Vector3.zero, "Pointer");

            dots = new GameObject[Mathf.Max(1, hitsToWin)];
            for (int k = 0; k < dots.Length; k++)
                dots[k] = Visuals.Create(null, PrimitiveType.Sphere, Color.white, Vector3.one * 0.16f, barRoot, Vector3.zero, "Dot" + k);
            }

            timeTrack = Visuals.Create(null, PrimitiveType.Cube, new Color(0.3f, 0.3f, 0.38f), Vector3.one, barRoot, Vector3.zero, "TimeTrack");
            timeFill  = Visuals.Create(null, PrimitiveType.Cube, new Color(0.65f, 0.64f, 0.66f), Vector3.one, barRoot, Vector3.zero, "TimeFill");
            if (SpriteBar)
            {
                // With the Drive art there is no time bar (not in the reference): hide the drawn one.
                timeTrack.SetActive(false);
                timeFill.SetActive(false);
            }
        }

        // ---------- الجولة ----------
        void ResetState()
        {
            Elapsed = 0f; pos = 0f; dir = 1f; spd = pointerSpeed;
            zc = 0.5f; zw = zoneWidth; Hits = 0; Misses = 0;
            hasFx = false; pen = 0f; acc = 0f; tap = false;
            Drowned = false; taps.Clear();
        }

        public void StartGame()
        {
            CancelInvoke(nameof(ReturnToHost));
            ResetState();
            CurrentState = State.Playing;
            onGameStarted?.Invoke();
        }

        // ---------- الحلقة ----------
        void Update()
        {
            float d = Mathf.Min(0.1f, Time.deltaTime);
            clock += d;
            shake = Mathf.Max(0f, shake - d);

            bool key = InputHelper.KeyPressed(), touch = InputHelper.TapPressed();

            switch (CurrentState)
            {
                case State.Title:
                    if (key || touch) StartGame();
                    break;

                case State.Playing:
                    if (key || touch) tap = true;
                    acc += d;
                    while (acc >= Step && CurrentState == State.Playing) { Simulate(Step); acc -= Step; }
                    break;

                case State.End:
                    // باللمس ما منعيد (مشان ما ينكبس غلط وقت ما بدك تكبس BACK)، بس بالكيبورد أو الزر
                    if (key && useBuiltInUI && allowRetry) StartGame();
                    break;
            }

            UpdateLayout();
            UpdateVisuals();
        }

        // نفس boatStep باللعبة
        void Simulate(float dt)
        {
            if (hasFx) fxK += dt * 1.6f;
            Elapsed += dt;

            if (pen > 0f) { pen -= dt; tap = false; }        // وقت الوقعة: ما بتقدر تكبس
            else pos += dir * spd * dt;

            if (pos > 1f) { pos = 2f - pos; dir = -1f; }
            if (pos < 0f) { pos = -pos; dir = 1f; }

            if (tap)
            {
                tap = false;
                bool ok = Mathf.Abs(pos - zc) <= zw / 2f;
                hasFx = true; fxOk = ok; fxK = 0f;
                taps.Add(ok);
                spd *= speedUp;
                zc = 0.18f + Random.value * 0.64f;

                if (ok)
                {
                    Hits++;
                    zw *= zoneShrink;
                    Play(hitClip);
                    onHit?.Invoke(Hits);
                }
                else
                {
                    Misses++;
                    shake = 0.45f;
                    pen = missPenalty;
                    Play(missClip);
                    onMiss?.Invoke(Misses);
                    if (maxMisses > 0 && Misses >= maxMisses)
                    {
                        // وقع بالبحر
                        Drowned = true;
                        Finish();
                        return;
                    }
                }
            }

            if (Hits >= hitsToWin || Elapsed >= maxTime) Finish();
        }

        void Finish()
        {
            Elapsed = Mathf.Min(Elapsed, maxTime);
            int idx = Mathf.Clamp(Hits, 0, years.Length - 1);
            ResultYears = years.Length > 0 ? years[idx] : 0f;
            CurrentState = State.End;
            Play(!Drowned && Hits >= goodResultHits ? goodEndClip : badEndClip);
            onGameFinished?.Invoke(Hits);
            if (autoReturn) Invoke(nameof(ReturnToHost), autoReturnDelay);
        }

        void Play(AudioClip c) { if (c != null) sfx.PlayOneShot(c); }

        // ---- الرجوع للعبة الأساسية مع عدد الثبتات ----
        public void ReturnToHost()
        {
            CancelInvoke(nameof(ReturnToHost));
            MiniGameLoader.Finish(Result);
        }

        // ---------- التوزيع (نفس نسب نسخة الـ HTML) ----------
        void UpdateLayout()
        {
            if (cam == null) { halfH = cameraSize; halfW = cameraSize * 1.78f; }
            else
            {
                // الشاشة الطولية: كبّر الكاميرا مشان يضل العرض 5.6 على الأقل
                if (setupCamera) cam.orthographicSize = Mathf.Max(cameraSize, 2.8f / Mathf.Max(0.1f, cam.aspect));
                halfH = cam.orthographicSize;
                halfW = halfH * cam.aspect;
            }
            float H = halfH * 2f;
            float gFromTop = H * (H > 7f ? 0.7f : 0.79f);
            seaY = halfH - gFromTop;
            barY = halfH - Mathf.Max(2.15f, gFromTop * 0.44f);
            barW = Mathf.Min(5.2f, halfW * 2f - 0.64f);
            if (SpriteBar)
            {
                barY = halfH - 2.6f;
                barW = Mathf.Min(spriteBarWidth, halfW * 2f - 0.64f);
            }
        }

        void UpdateVisuals()
        {
            float storm = CurrentState == State.Title ? 1f : Misses;

            // البحر يبلّش تحت خط الأفق بـ 0.7
            moon.localPosition = new Vector3(Mathf.Min(halfW * 0.64f, halfW - 0.6f), halfH - 1.4f, 2.9f);
            float seaTop = seaY + 0.7f;
            sea.transform.localPosition = new Vector3(0, seaTop - 5f, 1f);
            for (int r = 0; r < waves.Length; r++)
            {
                float y = seaTop - 0.08f - r * 0.22f + Mathf.Sin(clock * (1.6f + storm * 0.4f) + r) * (0.06f + storm * 0.03f);
                waves[r].transform.localPosition = new Vector3(0, y, 0.8f);
            }

            // البلم بيتأرجح، وبيرتجف بعد الغلطة
            float bad = hasFx && !fxOk && fxK < 1f ? Mathf.Sin(fxK * 22f) * 0.22f * (1f - fxK) : 0f;
            float angle = Mathf.Sin(clock * 2.4f) * (0.06f + storm * 0.05f) + bad;
            boatRoot.localPosition = new Vector3(0, seaY - 0.14f + Mathf.Sin(clock * 2.4f + 1f) * 0.08f, 0);
            boatRoot.localRotation = Quaternion.Euler(0, 0, -angle * Mathf.Rad2Deg);

            // اللاعب بينطّ شوي لما يثبت
            float bump = hasFx && fxOk && fxK < 1f ? 0.15f * (1f - fxK) : 0f;
            if (player != null) player.transform.localPosition = new Vector3(0, 0.24f + bump, 0f);

            // هزة الكاميرا
            if (cam != null && setupCamera)
            {
                Vector3 off = shake > 0f ? new Vector3(Random.Range(-0.07f, 0.07f), Random.Range(-0.07f, 0.07f), 0) * shake : Vector3.zero;
                cam.transform.position = camBase + off;
            }

            // الشريط بيبيّن بس وقت اللعب
            bool playing = CurrentState == State.Playing;
            barRoot.gameObject.SetActive(playing);
            if (!playing) return;

            barRoot.localPosition = new Vector3(0, barY, -1f);
            float timeY = -0.77f;
            if (SpriteBar)
            {
                const float sh = 0.7f;
                float inner = barW * 0.97f;
                FitSprite(trackSR, 0, 0, barW, sh);
                FitSprite(zoneSR, (zc - 0.5f) * inner, 0, Mathf.Max(0.02f, zw * inner), sh * 0.72f);
                if (pointerSprite != null)
                {
                    Vector2 ps = pointerSprite.bounds.size;
                    float ph = sh * 1.35f;
                    FitSprite(pointerSR, (pos - 0.5f) * inner, 0, ph * ps.x / Mathf.Max(0.0001f, ps.y), ph);
                }
                const float slot = 0.6f, gap = 0.78f;
                for (int k = 0; k < slotSRs.Length; k++)
                {
                    slotSRs[k].sprite = k < taps.Count ? (taps[k] ? slotHitSprite : slotMissSprite) : slotEmptySprite;
                    FitSprite(slotSRs[k], (k - (slotSRs.Length - 1) / 2f) * gap, 1.05f, slot, slot);
                }
                timeY = -0.6f;
            }
            else
            {
            float h = 0.22f;
            SetBox(barRoot.GetChild(0).gameObject, 0, 0, 0.3f, barW + 0.1f, h + 0.1f);
            SetBox(barTrack, 0, 0, 0.2f, barW, h);
            SetBox(barZone, (zc - 0.5f) * barW, 0, 0.1f, zw * barW, h);
            SetBox(barPointer, (pos - 0.5f) * barW, 0, 0f, 0.06f, 0.4f);

            for (int k = 0; k < dots.Length; k++)
            {
                dots[k].transform.localPosition = new Vector3(0.4f - k * 0.22f, -0.48f, 0f);
                Visuals.SetColor(dots[k], k < Hits ? zoneColor : new Color(0.4f, 0.38f, 0.42f));
            }
            }

            float tFrac = 1f - Mathf.Clamp01(Elapsed / maxTime);
            SetBox(timeTrack, 0, timeY, 0.1f, barW, 0.04f);
            SetBox(timeFill, -barW / 2f + barW * tFrac / 2f, timeY, 0f, Mathf.Max(0.001f, barW * tFrac), 0.04f);
        }

        static void SetBox(GameObject go, float x, float y, float z, float w, float h)
        {
            go.transform.localPosition = new Vector3(x, y, z);
            go.transform.localScale = new Vector3(w, h, 0.1f);
        }

        // ---------- واجهة بسيطة للتجربة (بتلغيها بـ useBuiltInUI = false) ----------
        Texture2D shadeTex, cellTex, cellOnTex;

        static Texture2D Tex(Color c) { var t = new Texture2D(1, 1); t.SetPixel(0, 0, c); t.Apply(); return t; }

        GUIStyle Lbl(float size, Color c, bool bold)
        {
            var s = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(8, Mathf.RoundToInt(size)), alignment = TextAnchor.MiddleCenter, wordWrap = true };
            s.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            s.normal.textColor = c;
            return s;
        }

        static string YearsText(float y)
        {
            if (Mathf.Approximately(y, 0.5f)) return "half a year";
            if (Mathf.Approximately(y, 1f)) return "1 year";
            return (y % 1f != 0f ? y.ToString("0.0") : y.ToString("0")) + " years";
        }

        void OnGUI()
        {
            if (!useBuiltInUI || cam == null) return;
            if (shadeTex == null)
            {
                shadeTex = Tex(new Color(0.16f, 0.09f, 0.15f, 0.65f));
                cellTex = Tex(new Color(1f, 0.96f, 0.9f, 0.1f));
                cellOnTex = Tex(zoneColor);
            }

            // وحدة الواجهة = 100 بكسل من نسخة الـ HTML (شاشة مرجعية 540 طول)
            float unitPx = Screen.height / (cam.orthographicSize * 2f) / 100f;   // بكسل شاشة لكل بكسل HTML
            GUI.matrix = Matrix4x4.Scale(new Vector3(unitPx, unitPx, 1f));
            float W = Screen.width / unitPx, Hh = Screen.height / unitPx, c = W / 2f;
            float by = (cam.orthographicSize - barY) * 100f;   // مكان الشريط من فوق (بوحدات HTML)

            Color cream = new Color(1f, 0.96f, 0.9f), peach = new Color(1f, 0.85f, 0.69f), gold = zoneColor, pink = new Color(1f, 0.55f, 0.61f);
            Rect Row(float y, float h) => new Rect(20f, y - h / 2f, W - 40f, h);

            if (CurrentState == State.Title)
            {
                GUI.DrawTexture(new Rect(0, 0, W, Hh), shadeTex);
                GUI.Label(Row(by - 70, 80), "THE BOAT", Lbl(64, cream, true));
                GUI.Label(Row(by - 20, 30), "The smuggler put you on the boat. The sea is rough, and you have to stay steady.", Lbl(18, peach, false));
                GUI.Label(Row(by + 10, 30), "Press SPACE or tap when the pointer is on the yellow.", Lbl(18, peach, false));
                GUI.Label(Row(by + 40, 30), $"Every steady shrinks the yellow and speeds up the waves. {maxTime:0} seconds max.", Lbl(16, new Color(1f, 0.85f, 0.69f, 0.7f), false));
                GUI.Label(Row(by + 82, 40), "Press SPACE or tap to start", Lbl(24, gold, true));
                return;
            }

            if (CurrentState == State.Playing)
            {
                if (!SpriteBar)
                {
                    GUI.Label(Row(by - 48, 44), "STAY STEADY ON THE BOAT", Lbl(32, cream, true));
                    GUI.Label(Row(by - 16, 24), "Press SPACE or tap when the pointer is on the yellow", Lbl(16, peach, false));
                }
                if (Misses > 0)
                    GUI.Label(new Rect(c - 220, by + 40, 120, 24), "Misses: " + Misses, Lbl(16, pink, false));
                if (ShowingFeedback)
                    GUI.Label(Row(by + 98, 36), fxOk ? "Steady!" : "You almost fell! Lost time.", Lbl(22, fxOk ? gold : pink, true));
                else
                    GUI.Label(Row(by + 96, 30), "The more and faster you steady, the fewer years it takes", Lbl(15, peach, false));
                return;
            }

            // النهاية
            GUI.DrawTexture(new Rect(0, 0, W, Hh), shadeTex);
            float y0 = by - 40;
            bool good = Hits >= goodResultHits;
            var btn = new GUIStyle(GUI.skin.button) { fontSize = 20, fontStyle = FontStyle.Bold };
            bool canGoBack = MiniGameLoader.IsRunning;
            if (Drowned)
            {
                GUI.Label(Row(y0 - 60, 56), "You fell into the sea", Lbl(40, pink, true));
                GUI.Label(Row(y0 - 12, 32), "You couldn't keep your balance and the waves took you", Lbl(22, cream, true));
                GUI.Label(Row(y0 + 22, 26), $"Steadies: {Hits}     Misses: {Misses}", Lbl(16, peach, false));
                float dbw = 200f;
                if (allowRetry && GUI.Button(new Rect(c - dbw - 6f, y0 + 60, dbw, 44), "PLAY AGAIN", btn)) StartGame();
                if (canGoBack && GUI.Button(new Rect(allowRetry ? c + 6f : c - dbw / 2f, y0 + 60, dbw, 44), "BACK", btn)) ReturnToHost();
                return;
            }
            GUI.Label(Row(y0 - 60, 56), good ? "Steady, and you reached the shore" : "The sea, the border, the camp", Lbl(40, good ? gold : cream, true));
            GUI.Label(Row(y0 - 12, 32), $"It took {YearsText(ResultYears)} of your life to arrive", Lbl(22, cream, true));
            GUI.Label(Row(y0 + 22, 26), $"Steadies: {Hits} of {hitsToWin}     Misses: {Misses}     Time: {Elapsed:0.0}s", Lbl(16, peach, false));

            // جدول السنين
            int n = years.Length;
            if (n > 0)
            {
                float tw = Mathf.Min(460f, W - 60f), cw = tw / n, left = c - tw / 2f;
                for (int i = 0; i < n; i++)
                {
                    bool on = i == Mathf.Clamp(Hits, 0, n - 1);
                    var r = new Rect(left + cw * i + 2, y0 + 44, cw - 4, 46);
                    GUI.DrawTexture(r, on ? cellOnTex : cellTex);
                    Color tc = on ? new Color(0.16f, 0.09f, 0.15f) : cream;
                    GUI.Label(new Rect(r.x, r.y + 2, r.width, 20), i + " steady", Lbl(13, on ? tc : peach, true));
                    GUI.Label(new Rect(r.x, r.y + 22, r.width, 22), years[i].ToString("0.#") + " yr", Lbl(14, tc, true));
                }
            }
            GUI.Label(Row(y0 + 108, 22), "The more you steady, the fewer years at sea", Lbl(13, new Color(1f, 0.85f, 0.69f, 0.7f), false));

            int nb = (allowRetry ? 1 : 0) + (canGoBack ? 1 : 0);
            float bw = 200f, gap = 12f, total = nb * bw + Mathf.Max(0, nb - 1) * gap;
            float bx = c - total / 2f, byb = y0 + 128;
            if (allowRetry && GUI.Button(new Rect(bx, byb, bw, 44), "PLAY AGAIN", btn)) { StartGame(); return; }
            if (allowRetry) bx += bw + gap;
            if (canGoBack && GUI.Button(new Rect(bx, byb, bw, 44), "BACK", btn)) ReturnToHost();
        }
    }
}
