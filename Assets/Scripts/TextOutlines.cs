using TMPro;
using UnityEngine;

/// <summary>
/// Outline system disabled.
/// Kept for compatibility with existing scripts.
/// </summary>
public class TextOutlines : MonoBehaviour
{
    public static float Width = 0f;
    public static Color32 Color = new Color32(20, 20, 20, 255);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        var existing = FindFirstObjectByType<TextOutlines>();

        if (existing != null)
            Destroy(existing.gameObject);
    }

    /// <summary>
    /// Kept for compatibility.
    /// Does not modify TMP materials or outline properties.
    /// </summary>
    public static void Apply(
        TMP_Text text,
        float width,
        Color32 color)
    {
        // Outline disabled.
    }
}
