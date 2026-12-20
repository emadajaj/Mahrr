using UnityEngine;

namespace MiniGames.CementCatch
{
    // منطق الكيس النازل فقط (حركة + دوران + تمايل)
    public class CatchBag : MonoBehaviour
    {
        public float FallSpeed { get; private set; }

        float gravity, spin, angle, sway;

        public static CatchBag Spawn(CatchGameManager gm, Vector3 position)
        {
            var root = new GameObject("Bag");
            root.transform.SetParent(gm.transform, true);
            root.transform.position = position;

            Visuals.Create(gm.bagVisualPrefab, gm.bagColor, gm.bagSize, root.transform, Vector3.zero, "BagVisual");

            var b = root.AddComponent<CatchBag>();
            b.FallSpeed = Random.Range(gm.bagFallMin, gm.bagFallMax);
            b.gravity   = gm.bagGravity;
            b.spin      = Random.Range(-1.5f, 1.5f);
            b.angle     = Random.Range(-0.3f, 0.3f);
            b.sway      = Random.Range(0f, Mathf.PI * 2f);
            return b;
        }

        public void Tick(float dt)
        {
            sway      += dt * 2f;
            FallSpeed += gravity * dt;
            angle     += spin * dt;

            var p = transform.position;
            p.y -= FallSpeed * dt;
            p.x += Mathf.Sin(sway) * 0.35f * dt;
            transform.position = p;
            transform.rotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
        }
    }
}
