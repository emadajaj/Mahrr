using UnityEngine;

/// <summary>Short grow-and-fade blast effect.</summary>
public class Explosion : MonoBehaviour
{
    private SpriteRenderer sr;
    private float size;
    private float elapsed;
    private const float Duration = 0.35f;

    public static void Spawn(Vector3 position, Sprite sprite, float size, int sortingOrder)
    {
        var go = new GameObject("Explosion");
        go.transform.position = position;
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite != null ? sprite : RuntimeSprites.Circle;
        renderer.color = sprite != null ? Color.white : new Color(1f, 0.55f, 0.1f);
        renderer.sortingOrder = sortingOrder;
        var e = go.AddComponent<Explosion>();
        e.sr = renderer;
        e.size = size;
        go.transform.localScale = Vector3.one * size * 0.2f;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / Duration);
        transform.localScale = Vector3.one * Mathf.Lerp(size * 0.2f, size, t);
        Color c = sr.color;
        c.a = 1f - t;
        sr.color = c;
        if (t >= 1f) Destroy(gameObject);
    }
}
