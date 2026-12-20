using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace MiniGames.CementCatch
{
    // =============================================================
    //  ميني غيم: لقّاط الشمينتو
    //  - حط هالسكربت على GameObject فاضي واضغط Play
    //  - كل الإعدادات والأشكال بتتغيّر من الـ Inspector
    //  - لما تخلص الجولة بيطلق onGameFinished مع عدد الأكياس
    // =============================================================
    public class CatchGameManager : MonoBehaviour
    {
        [Header("Rules - القواعد")]
        public int   totalBags = 8;
        public float duration  = 20f;

        [Header("Player - اللاعب")]
        public float   baseSpeed      = 9f;
        [Range(0f, 0.3f)] public float slowPerBag = 0.105f;   // كل كيس بينقّص 10.5%
        [Range(0.05f, 1f)] public float minSpeedFactor = 0.16f;
        public Vector2 playerSize = new Vector2(1f, 1f);

        [Header("Bags - الأكياس")]
        public Vector2 bagSize    = new Vector2(0.5f, 0.5f);
        public float   bagFallMin = 2.8f;
        public float   bagFallMax = 4.6f;
        public float   bagGravity = 0.7f;

        [Header("Visuals - الأشكال (اختياري)")]
        [Tooltip("حط هون Prefab شخصيتك. إذا فاضي بيطلع مكعب")]
        public GameObject playerVisualPrefab;
        [Tooltip("حط هون Prefab الكيس. إذا فاضي بيطلع مكعب صغير")]
        public GameObject bagVisualPrefab;
        public Color playerColor = new Color(0.95f, 0.61f, 0.07f);
        public Color bagColor    = new Color(0.85f, 0.79f, 0.64f);

        [Header("Scene - المشهد")]
        public float groundY     = -4.5f;
        public bool  setupCamera = true;
        public float cameraSize  = 6f;
        public bool  buildGround = true;

        [Header("Flow - التشغيل")]
        public bool startOnAwake = false;   // true = تبلّش فوراً بدون شاشة البداية
        public bool useBuiltInUI = true;    // false إذا بدك تعمل واجهتك الخاصة

        [Header("Return - الرجوع للعبة الأساسية")]
        [Tooltip("ترجع لحالها بعد النهاية بدون ما يكبس اللاعب زر Back")]
        public bool  autoReturn      = false;
        public float autoReturnDelay = 2.5f;

        [Header("Events - الأحداث")]
        public UnityEvent        onGameStarted;
        public UnityEvent<int>   onBagCaught;     // العدد الحالي
        public UnityEvent        onBagMissed;
        public UnityEvent<int>   onGameFinished;  // النتيجة النهائية

        // ---- قيم بتقدر تقراها من واجهتك ----
        public enum State { Ready, Playing, Finished }
        public State CurrentState { get; private set; } = State.Ready;
        public int   Caught       => player != null ? player.Count : 0;
        public float TimeLeft     => Mathf.Max(0f, duration - t);
        public float SpeedFactor  => player != null ? player.SpeedFactor : 1f;

        Camera cam;
        CatchPlayer player;
        readonly List<CatchBag> bags = new List<CatchBag>();
        float[] spawnTimes;
        int spawned;
        float t;
        float halfWidth;

        void Awake()
        {
            if (setupCamera) SetupCamera();
            cam = Camera.main;

            if (buildGround)
            {
                var ground = Visuals.Create(null, new Color(0.55f, 0.43f, 0.29f), new Vector2(80f, 4f),
                                            transform, new Vector3(0, groundY - 2f, 1f), "Ground");
                ground.transform.localScale = new Vector3(80f, 4f, 2f);
                ground.transform.position   = new Vector3(0, groundY - 2f, 1f);
            }

            var p = new GameObject("Player");
            p.transform.SetParent(transform, false);
            p.transform.position = new Vector3(0, groundY, 0);
            player = p.AddComponent<CatchPlayer>();
            player.Init(this);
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
                // تأكد إن الكاميرا جوّا مشهد الميني غيم، مشان تنمسح معه
                SceneManager.MoveGameObjectToScene(go, gameObject.scene);
            }
            c.orthographic = true;
            c.orthographicSize = cameraSize;
            c.transform.SetPositionAndRotation(new Vector3(0, 0, -10), Quaternion.identity);
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(0.44f, 0.72f, 1f);
        }

        // ---- نادِ عليها من لعبتك لتبلّش جولة ----
        public void StartGame()
        {
            CancelInvoke(nameof(ReturnToHost));
            foreach (var b in bags) if (b != null) Destroy(b.gameObject);
            bags.Clear();
            player.ResetPlayer();
            t = 0f;
            spawned = 0;

            // أوقات نزول عشوائية ومتفاوتة خلال المدة
            spawnTimes = new float[totalBags];
            for (int i = 0; i < totalBags; i++)
                spawnTimes[i] = 0.6f + Random.value * Mathf.Max(0.5f, duration - 3.2f);
            System.Array.Sort(spawnTimes);
            for (int i = 1; i < totalBags; i++)
                if (spawnTimes[i] - spawnTimes[i - 1] < 0.45f)
                    spawnTimes[i] = spawnTimes[i - 1] + 0.45f;

            CurrentState = State.Playing;
            onGameStarted?.Invoke();
        }

        void SpawnBag()
        {
            float margin = bagSize.x / 2f + 0.2f;
            float x = Random.Range(-halfWidth + margin, halfWidth - margin);
            float y = cam != null ? cam.transform.position.y + cam.orthographicSize + bagSize.y : 7f;
            bags.Add(CatchBag.Spawn(this, new Vector3(x, y, 0f)));
            spawned++;
        }

        void Update()
        {
            halfWidth = cam != null ? cam.orthographicSize * cam.aspect : 8f;

            if (CurrentState != State.Playing)
            {
                if (useBuiltInUI && InputHelper.StartPressed()) StartGame();
                return;
            }

            float dt = Mathf.Min(Time.deltaTime, 0.033f);
            t += dt;

            while (spawned < totalBags && t >= spawnTimes[spawned]) SpawnBag();

            player.Tick(dt, InputHelper.Horizontal(), halfWidth);

            float top       = player.StackTopY;
            float stackX    = player.StackTopX;
            float catchHalf = playerSize.x * 0.5f + bagSize.x * 0.4f;

            for (int i = bags.Count - 1; i >= 0; i--)
            {
                var b = bags[i];
                b.Tick(dt);
                Vector3 bp = b.transform.position;
                float bottom = bp.y - bagSize.y / 2f;

                // انمسك؟
                if (bottom <= top && bottom >= top - 0.5f - b.FallSpeed * dt &&
                    Mathf.Abs(bp.x - stackX) < catchHalf)
                {
                    player.AddBag(b);
                    bags.RemoveAt(i);
                    onBagCaught?.Invoke(player.Count);
                    continue;
                }

                // وقع عالأرض
                if (bottom <= groundY)
                {
                    Destroy(b.gameObject);
                    bags.RemoveAt(i);
                    onBagMissed?.Invoke();
                }
            }

            if (t >= duration && spawned >= totalBags && bags.Count == 0)
            {
                CurrentState = State.Finished;
                onGameFinished?.Invoke(player.Count);
                if (autoReturn) Invoke(nameof(ReturnToHost), autoReturnDelay);
            }
        }

        // ---- الرجوع للعبة الأساسية مع النتيجة ----
        public void ReturnToHost()
        {
            CancelInvoke(nameof(ReturnToHost));
            MiniGameLoader.Finish(Caught);
        }

        // ---- واجهة بسيطة للتجربة (بتلغيها بـ useBuiltInUI = false) ----
        void OnGUI()
        {
            if (!useBuiltInUI) return;
            float s = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float vw = Screen.width / s;

            var big = new GUIStyle(GUI.skin.box) { fontSize = 24, alignment = TextAnchor.MiddleCenter };

            if (CurrentState != State.Ready)
            {
                string hud = $"Time: {Mathf.CeilToInt(TimeLeft)}   Bags: {Caught}/{totalBags}   Speed: {Mathf.RoundToInt(SpeedFactor * 100)}%";
                GUI.Box(new Rect(vw / 2f - 260f, 14f, 520f, 46f), hud, big);
            }

            if (CurrentState == State.Playing) return;

            string title = CurrentState == State.Ready
                ? "Catch the falling bags!\nEach bag slows you down."
                : $"Finished!  You caught {Caught} / {totalBags}";
            GUI.Box(new Rect(vw / 2f - 260f, 260f, 520f, 110f), title, big);

            var btn = new GUIStyle(GUI.skin.button) { fontSize = 24 };
            bool canGoBack = CurrentState == State.Finished && MiniGameLoader.IsRunning;
            float bx = canGoBack ? vw / 2f - 235f : vw / 2f - 110f;

            if (GUI.Button(new Rect(bx, 390f, 220f, 56f),
                           CurrentState == State.Ready ? "START" : "PLAY AGAIN", btn))
                StartGame();

            if (canGoBack && GUI.Button(new Rect(vw / 2f + 15f, 390f, 220f, 56f), "BACK", btn))
                ReturnToHost();
        }
    }
}
