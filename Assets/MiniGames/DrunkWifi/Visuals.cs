using UnityEngine;
using UnityEngine.Rendering;

namespace MiniGames.DrunkWifi
{
    // الأشكال المؤقتة (مكعب، أسطوانة، كرة).
    // إذا حطيت Prefab بالـ Inspector، بينعمل هو بدل الشكل.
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

        public static GameObject Create(GameObject prefab, PrimitiveType shape, Color color, Vector3 scale,
                                        Transform parent, Vector3 localPos, string name)
        {
            GameObject go;
            if (prefab != null)
            {
                go = Object.Instantiate(prefab, parent);
                go.transform.localPosition = localPos;
            }
            else
            {
                go = GameObject.CreatePrimitive(shape);
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
                var r = go.GetComponent<Renderer>();
                r.sharedMaterial = new Material(GetShader());   // مادة خاصة بكل شكل مشان نغيّر لونه
                r.shadowCastingMode = ShadowCastingMode.Off;
                go.transform.SetParent(parent, false);
                go.transform.localPosition = localPos;
                go.transform.localScale = scale;
                SetColor(go, color);
            }
            go.name = name;
            return go;
        }

        // بيغيّر لون الشكل المؤقت (ما بيأثر على الـ Prefab تبعك)
        public static void SetColor(GameObject go, Color c)
        {
            if (go == null) return;
            var r = go.GetComponent<Renderer>();
            if (r == null || r.sharedMaterial == null) return;
            var m = r.sharedMaterial;
            if (m.HasProperty("_BaseColor"))  m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color"))      m.SetColor("_Color", c);
            if (m.HasProperty("_UnlitColor")) m.SetColor("_UnlitColor", c);
        }
    }
}
