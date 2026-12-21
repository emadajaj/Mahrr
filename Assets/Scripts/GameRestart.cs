using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Starts a completely new run: closes any open mini game, clears the mini game loader,
/// resets time and loads the main scene fresh, so nothing from the last run is left.
/// </summary>
public static class GameRestart
{
    private const string MainScene = "SampleScene";

    public static void Restart()
    {
        Time.timeScale = 1f;
        MiniGames.MiniGameLoader.ResetState();
        Player.Instance = null;
        GameManager.Instance = null;
        // Single mode unloads every other loaded scene (mini games) too.
        SceneManager.LoadScene(MainScene, LoadSceneMode.Single);
    }
}
