using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MiniGames
{
    // =============================================================
    //  فتح أي ميني غيم بمشهد منفصل، والرجوع للعبة الأساسية مع النتيجة
    //
    //  من لعبتك:      MiniGameLoader.Open("CementCatch");
    //  من الميني غيم: MiniGameLoader.Finish(score);
    //  استقبال النتيجة: MiniGameLoader.OnMiniGameFinished += (name, score) => { ... };
    //
    //  keepWorld = true  (الافتراضي): عالم لعبتك بيضل محمّل ومخفي،
    //                    وبترجع لنفس المكان ونفس الحالة.
    //  keepWorld = false: بيسكّر مشهدك، وبيرجع يحمّله من جديد بالآخر.
    // =============================================================
    public static class MiniGameLoader
    {
        public static bool   IsRunning       => current != null;
        public static string CurrentMiniGame => current;
        public static string LastMiniGame { get; private set; }
        public static int    LastScore    { get; private set; } = -1;

        // (اسم الميني غيم، النتيجة) بينطلق بعد ما ترجع للعبة الأساسية
        public static event Action<string, int> OnMiniGameFinished;

        static string current;
        static bool   keepWorldMode;
        static bool   busy;
        static Scene  hostScene;
        static string hostSceneName;
        static readonly List<GameObject> hidden = new List<GameObject>();

        // تصفير الحالة عند كل Play بالمحرر (حتى لو Domain Reload مطفي)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => ResetState();

        /// <summary>Forgets any open mini game, hidden world and listeners (used for a new run).</summary>
        public static void ResetState()
        {
            keepWorldMode = false;
            current = null; busy = false; hidden.Clear();
            LastMiniGame = null; LastScore = -1;
            OnMiniGameFinished = null;
        }

        public static void Open(string sceneName, bool keepWorld = true)
        {
            if (busy || current != null)
            {
                Debug.LogWarning($"[MiniGames] A mini game is already open ({current}).");
                return;
            }
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[MiniGames] Scene '{sceneName}' is not in Build Settings. " +
                               "Use the menu: MiniGames > ... > Create Scene");
                return;
            }

            busy = true;
            current = sceneName;
            keepWorldMode = keepWorld;
            hostScene = SceneManager.GetActiveScene();
            hostSceneName = hostScene.name;

            if (keepWorld)
            {
                // نخبّي عالم اللعبة (كاميرا، شخصية، واجهة...) بدون ما نمسحه
                hidden.Clear();
                foreach (var go in hostScene.GetRootGameObjects())
                {
                    if (!go.activeSelf) continue;
                    go.SetActive(false);
                    hidden.Add(go);
                }

                var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                op.completed += _ =>
                {
                    var s = SceneManager.GetSceneByName(sceneName);
                    if (s.IsValid()) SceneManager.SetActiveScene(s);
                    busy = false;
                };
            }
            else
            {
                SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
                busy = false;
            }
        }

        public static void Finish(int score)
        {
            if (current == null)
            {
                // الميني غيم انفتحت لحالها (مثلاً للتجربة بالمحرر)
                Debug.Log($"[MiniGames] Finished (standalone). Score: {score}");
                return;
            }
            if (busy) return;
            busy = true;

            string finished = current;
            LastMiniGame = finished;
            LastScore = score;

            if (keepWorldMode)
            {
                var mini = SceneManager.GetSceneByName(finished);
                if (hostScene.IsValid()) SceneManager.SetActiveScene(hostScene);

                Action done = () =>
                {
                    foreach (var go in hidden) if (go != null) go.SetActive(true);
                    hidden.Clear();
                    current = null;
                    busy = false;
                    OnMiniGameFinished?.Invoke(finished, score);
                };

                var op = mini.IsValid() ? SceneManager.UnloadSceneAsync(mini) : null;
                if (op == null) done();
                else op.completed += _ => done();
            }
            else
            {
                SceneManager.sceneLoaded += OnHostReloaded;
                SceneManager.LoadScene(hostSceneName, LoadSceneMode.Single);
            }
        }

        static void OnHostReloaded(Scene s, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= OnHostReloaded;
            string finished = current;
            current = null;
            busy = false;
            OnMiniGameFinished?.Invoke(finished, LastScore);
        }
    }
}
