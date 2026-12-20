using UnityEngine;
using UnityEngine.Rendering;

namespace MiniGames.CementCatch
{
    // الشكل المؤقت: مكعب ملوّن.
    // إذا حطيت Prefab (صورة/سبرايت/موديل) بالـ Inspector، بينعمل هو بدل المكعب.
    public static class Visuals
    {
        static Shader _shader;

        static Shader GetShader()
        {
            if (_shader != null) return _shader;
            string[] names = GraphicsSettings.currentRenderPipeline != null
                ? new[] { "Universal Render Pipeline/Unlit", "HDRP/Unlit", "Sprites/Default" }
                : new[] { "Unlit/Color", "Sprites/Default", "Standard" };
            foreach (var n in names)
            {
                var s = Shader.Find(n);
                if (s != null) { _shader = s; break; }
            }
            return _shader;
        }

        static Material Mat(Color c)
        {
            var m = new Material(GetShader());
            if (m.HasProperty("_BaseColor"))  m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color"))      m.SetColor("_Color", c);
            if (m.HasProperty("_UnlitColor")) m.SetColor("_UnlitColor", c);
            return m;
        }

        // بيعمل الشكل كابن لـ parent، ومركزه بـ localCenter
        public static GameObject Create(GameObject prefab, Color color, Vector2 size,
                                        Transform parent, Vector3 localCenter, string name)
        {
            GameObject go;
            if (prefab != null)
            {
                go = Object.Instantiate(prefab, parent);
                go.transform.localPosition = localCenter;
                // حجم الـ Prefab بيضل متل ما انت عامله
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
                var r = go.GetComponent<Renderer>();
                r.sharedMaterial = Mat(color);
                r.shadowCastingMode = ShadowCastingMode.Off;
                go.transform.SetParent(parent, false);
                go.transform.localPosition = localCenter;
                go.transform.localScale = new Vector3(size.x, size.y, size.x);
            }
            go.name = name;
            return go;
        }
    }
}
