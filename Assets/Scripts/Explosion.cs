using UnityEngine;

/// <summary>Plays the explosion frames (Drive: انيميشن البيئة/Rocket explosion) once, at their own size.</summary>
public class Explosion : MonoBehaviour
{
    private SpriteRenderer sr;
    private Sprite[] frames;
    private float fps;
    private float elapsed;

    public static void Spawn(Vector3 position, Sprite[] frames, float fps, int sortingOrder)
    {
        if (frames == null || frames.Length == 0) return;
        var go = new GameObject("Explosion");
        go.transform.position = position;
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = frames[0];
        renderer.sortingOrder = sortingOrder;
        var e = go.AddComponent<Explosion>();
        e.sr = renderer;
        e.frames = frames;
        e.fps = Mathf.Max(1f, fps);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        int index = Mathf.FloorToInt(elapsed * fps);
        if (index >= frames.Length)
        {
            Destroy(gameObject);
            return;
        }
        sr.sprite = frames[index];
    }
}
