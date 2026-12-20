using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MinigameLauncher : MonoBehaviour
{
    public static event Action<bool> OnMinigameFinished; // bool = won or lost

    [SerializeField] private string minigameSceneName = "LockpickMinigame";

    public void OpenMinigame()
    {
        // 1. Pause player input / main world here
        // e.g., PlayerMovements.enabled = false;

        // 2. Listen for completion
        OnMinigameFinished += HandleMinigameFinished;

        // 3. Load minigame on top without unloading the main scene
        SceneManager.LoadScene(minigameSceneName, LoadSceneMode.Additive);
    }

    private void HandleMinigameFinished(bool success)
    {
        OnMinigameFinished -= HandleMinigameFinished;

        // 4. Unload the minigame scene
        SceneManager.UnloadSceneAsync(minigameSceneName);

        // 5. Resume player input and run your follow-up function
        // e.g., PlayerMovements.enabled = true;
        if (success)
        {
            Debug.Log("Player won! Execute reward/next function.");
        }
    }

    // Helper the minigame can call when done
    public static void FinishMinigame(bool success)
    {
        OnMinigameFinished?.Invoke(success);
    }
}
