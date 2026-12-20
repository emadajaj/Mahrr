using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MiniGames.CementCatch.EditorTools
{
    // من القائمة فوق: MiniGames > Cement Catch > Create Scene
    // بيعمل المشهد CementCatch.unity، وبيحط فيه الكاميرا والمدير، وبيضيفه للـ Build Settings
    public static class CementCatchSceneBuilder
    {
        const string Root      = "Assets/MiniGames";
        const string GameDir   = Root + "/CementCatch";
        const string SceneDir  = GameDir + "/Scenes";
        const string ScenePath = SceneDir + "/CementCatch.unity";

        [MenuItem("MiniGames/Cement Catch/Create Scene")]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (System.IO.File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Cement Catch", "The scene already exists. Replace it?", "Replace", "Cancel"))
                return;

            EnsureFolder(Root, "Assets", "MiniGames");
            EnsureFolder(GameDir, Root, "CementCatch");
            EnsureFolder(SceneDir, GameDir, "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.44f, 0.72f, 1f);

            var game = new GameObject("CementCatch");
            game.AddComponent<CatchGameManager>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            Selection.activeGameObject = game;

            Debug.Log($"[MiniGames] Created {ScenePath} and added it to Build Settings.");
        }

        [MenuItem("MiniGames/Cement Catch/Open Scene")]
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
