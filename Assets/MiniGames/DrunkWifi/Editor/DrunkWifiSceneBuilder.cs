using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MiniGames.DrunkWifi.EditorTools
{
    // من القائمة فوق: MiniGames > Drunk Wi-Fi > Create Scene
    // بيعمل المشهد DrunkWifi.unity، وبيحط فيه الكاميرا والمدير، وبيضيفه للـ Build Settings
    public static class DrunkWifiSceneBuilder
    {
        const string Root      = "Assets/MiniGames";
        const string GameDir   = Root + "/DrunkWifi";
        const string SceneDir  = GameDir + "/Scenes";
        const string ScenePath = SceneDir + "/DrunkWifi.unity";

        [MenuItem("MiniGames/Drunk Wi-Fi/Create Scene")]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (System.IO.File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Drunk Wi-Fi", "The scene already exists. Replace it?", "Replace", "Cancel"))
                return;

            EnsureFolder(Root, "Assets", "MiniGames");
            EnsureFolder(GameDir, Root, "DrunkWifi");
            EnsureFolder(SceneDir, GameDir, "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.orthographic = true;
            cam.orthographicSize = 9.6f;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.07f, 0.08f, 0.11f);

            var game = new GameObject("DrunkWifi");
            game.AddComponent<WifiGameManager>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            Selection.activeGameObject = game;

            Debug.Log($"[MiniGames] Created {ScenePath} and added it to Build Settings.");
        }

        [MenuItem("MiniGames/Drunk Wi-Fi/Open Scene")]
        public static void OpenScene()
        {
            if (!System.IO.File.Exists(ScenePath)) { CreateScene(); return; }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        static void EnsureFolder(string path, string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, name);
        }

        static void AddToBuildSettings(string path)
        {
            var list = EditorBuildSettings.scenes.ToList();
            if (list.Any(s => s.path == path)) return;
            list.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
