using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Gives every text in the game (also texts made later, endings and mini games) a dark outline
/// so it reads on any background. Runs by itself; nothing to set up in the scene.
/// </summary>
public class TextOutlines : MonoBehaviour
{
    public static float Width = 0.22f;
    public static Color32 Color = new Color32(20, 20, 20, 255);

    private readonly HashSet<int> done = new HashSet<int>();
    private float nextScan;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        var go = new GameObject("Text Outlines");
        DontDestroyOnLoad(go);
        go.AddComponent<TextOutlines>();
    }

    /// <summary>Outline one text now (for texts with their own outline color, like the element labels).</summary>
    public static void Apply(TMP_Text text, float width, Color32 color)
    {
        if (text == null) return;
        text.outlineWidth = width;
        text.outlineColor = color;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextScan) return;
        nextScan = Time.unscaledTime + 0.25f;
        foreach (var text in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!done.Add(text.GetInstanceID())) continue;
            if (text.outlineWidth > 0f) continue; // already has its own outline
            Apply(text, Width, Color);
        }
    }
}
