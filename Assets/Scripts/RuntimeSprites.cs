using UnityEngine;

/// <summary>
/// Simple placeholder sprites drawn in code, used until real artwork is assigned
/// in the Inspector (missile, shell, explosion, heart).
/// </summary>
public static class RuntimeSprites
{
    private static Sprite square;
    private static Sprite circle;
    private static Sprite heart;

    public static Sprite Square => square != null ? square : (square = Make(4, (x, y, s) => true));

    public static Sprite Circle => circle != null ? circle : (circle = Make(64, (x, y, s) =>
    {
        float cx = x - s / 2f + 0.5f, cy = y - s / 2f + 0.5f;
        return cx * cx + cy * cy <= (s / 2f) * (s / 2f);
    }));

    public static Sprite Heart => heart != null ? heart : (heart = Make(64, (x, y, s) =>
    {
        // Classic implicit heart curve: (x^2 + y^2 - 1)^3 - x^2 y^3 <= 0
        float u = (x + 0.5f) / s * 2.6f - 1.3f;
        float v = (y + 0.5f) / s * 2.6f - 1.2f;
        float a = u * u + v * v - 1f;
        return a * a * a - u * u * v * v * v <= 0f;
    }));

    private static Sprite Make(int size, System.Func<int, int, int, bool> inside)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
            pixels[y * size + x] = inside(x, y, size) ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
