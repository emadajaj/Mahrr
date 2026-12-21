using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MiniGames.Boat.EditorTools
{
    // من القائمة فوق: MiniGames > Boat > Create Scene
    // بيعمل المشهد Boat.unity، وبيحط فيه الكاميرا والمدير، وبيضيفه للـ Build Settings
    public static class BoatSceneBuilder
    {
        const string Root      = "Assets/MiniGames";
        const string GameDir   = Root + "/Boat";
        const string SceneDir  = GameDir + "/Scenes";
        const string ScenePath = SceneDir + "/Boat.unity";

        [MenuItem("MiniGames/Boat/Create Scene")]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (System.IO.File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Boat", "The scene already exists. Replace it?", "Replace", "Cancel"))
                return;

            EnsureFolder(Root, "Assets", "MiniGames");
            EnsureFolder(GameDir, Root, "Boat");
            EnsureFolder(SceneDir, GameDir, "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.106f, 0.133f, 0.267f);

            var game = new GameObject("Boat");
            game.AddComponent<BoatGameManager>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            Selection.activeGameObject = game;

            Debug.Log($"[MiniGames] Created {ScenePath} and added it to Build Settings.");
        }

        [MenuItem("MiniGames/Boat/Open Scene")]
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
