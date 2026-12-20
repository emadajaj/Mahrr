using System.Collections.Generic;
using UnityEngine;

namespace MiniGames.CementCatch
{
    // منطق اللاعب: حركة يمين/يسار مع عطالة،
    // وكل كيس بيتكدّس فوقه وبينقّص سرعته
    public class CatchPlayer : MonoBehaviour
    {
        class Stacked { public Transform t; public float offset; public float tilt; }

        readonly List<Stacked> stack = new List<Stacked>();
        CatchGameManager gm;
        Transform stackRoot;
        float vx;

        public int   Count       => stack.Count;
        public float Velocity    => vx;
        public float SpeedFactor => Mathf.Max(gm.minSpeedFactor, 1f - gm.slowPerBag * stack.Count);

        // أعلى نقطة بالكومة (هون بينمسك الكيس الجاي)
        public float StackTopY => transform.position.y + gm.playerSize.y + stack.Count * gm.bagSize.y;
        public float StackTopX => transform.position.x + (stack.Count > 0 ? stack[stack.Count - 1].offset : 0f);

        public void Init(CatchGameManager manager)
        {
            gm = manager;
            // نقطة الارتكاز تحت (عند الرجلين)، والشكل فوقها
            Visuals.Create(gm.playerVisualPrefab, gm.playerColor, gm.playerSize,
                           transform, new Vector3(0, gm.playerSize.y / 2f, 0), "PlayerVisual");
            stackRoot = new GameObject("Stack").transform;
            stackRoot.SetParent(transform, false);
            stackRoot.localPosition = new Vector3(0, gm.playerSize.y, 0);
        }

        public void Tick(float dt, float input, float halfScreen)
        {
            float f     = SpeedFactor;
            float maxV  = gm.baseSpeed * f;
            float accel = 55f * f * f + 6f;            // التسارع بيضعف مع الوزن

            if (input != 0f)
            {
                vx += input * accel * dt;
            }
            else
            {
                float friction = (25f + 10f * f) * dt; // الوقوف كمان أبطأ مع الوزن
                vx = Mathf.Abs(vx) <= friction ? 0f : vx - Mathf.Sign(vx) * friction;
            }
            vx = Mathf.Clamp(vx, -maxV, maxV);

            var p = transform.position;
            p.x += vx * dt;
            float limit = halfScreen - gm.playerSize.x / 2f;
            if (p.x < -limit) { p.x = -limit; vx = 0f; }
            if (p.x >  limit) { p.x =  limit; vx = 0f; }
            transform.position = p;

            // الكومة بتميل عكس اتجاه الحركة (كل ما تعلى بتميل أكتر)
            float lean = -vx / gm.baseSpeed * 0.5f;
            for (int i = 0; i < stack.Count; i++)
            {
                var s = stack[i];
                float target = lean * (i + 1) * 0.08f;
                s.offset += (target - s.offset) * Mathf.Min(1f, dt * (6f - Mathf.Min(4f, i * 0.4f)));
                s.t.localPosition = new Vector3(s.offset, gm.bagSize.y / 2f + i * gm.bagSize.y, 0);
                s.t.localRotation = Quaternion.Euler(0, 0, (s.tilt + s.offset * 0.3f) * Mathf.Rad2Deg);
            }
        }

        public void AddBag(CatchBag bag)
        {
            var t = bag.transform;
            float offset = t.position.x - transform.position.x;
            Destroy(bag);                       // ما عاد نحتاج منطق النزول
            t.SetParent(stackRoot, true);
            stack.Add(new Stacked { t = t, offset = offset, tilt = Random.Range(-0.06f, 0.06f) });
        }

        public void ResetPlayer()
        {
            foreach (var s in stack) if (s.t != null) Destroy(s.t.gameObject);
            stack.Clear();
            vx = 0f;
            var p = transform.position; p.x = 0f; transform.position = p;
        }
    }
}
