using System.Collections.Generic;
using UnityEngine;

namespace MiniGames.DrunkWifi
{
    // إعدادات الحركة "السكرانة" (بتظهر بالـ Inspector تحت WifiGameManager)
    // الوحدات بالعالم: 1 وحدة = 100 بكسل من نسخة الـ HTML
    [System.Serializable]
    public class DrunkSettings
    {
        [Header("General")]
        public float intensity = 1f;

        [Header("Delayed response - التأخير")]
        public float inputDelay = 0.14f;    // ثانية
        public float followRate = 12f;

        [Header("Random drift - الانجراف")]
        public float driftSpeed = 1.5f;
        public float driftTurnSpeed = 0.8f;
        [Range(0f, 1f)] public float driftVariation = 0.6f;
        public float idleDriftScale = 0.4f;  // الانجراف وانت مش ماسكه

        [Header("Hand shake - رجفة الإيد وقت المسك")]
        public float holdShake = 0.7f;
        public float holdShakeFrequency = 1.1f;
        public float tremor = 0.05f;
        public float tremorFrequency = 8f;
        public float stillSpeed = 0.8f;      // كل ما وقفت إصبعك أكتر، بتزيد الرجفة
        public float stillRampTime = 0.4f;

        [Header("Center push - الدفشة عند الهدف")]
        public float pushSpeed = 0.21f;
        public float pushReleaseRadius = 0.4f;
        public float pushRampTime = 0.25f;
        public float pushCooldown = 1f;

        [Header("Edges")]
        public float edgePadding = 1.2f;
    }

    // منطق الحركة فقط (نسخة طبق الأصل عن DrunkMover بالـ HTML)
    // المواقع نسبةً لمركز الهدف
    public class DrunkMover
    {
        struct Sample { public float t; public Vector2 p; }

        readonly WifiGameManager gm;
        DrunkSettings S => gm.drunk;

        public Vector2 Position => pos;
        public bool    Dragging => dragging;
        public bool    InputEnabled { get; set; } = true;

        Vector2 pos, basePos, push, pushDir = Vector2.right, delayed, grab, prevDelayed, lockPos;
        bool pushActive, dragging, locked, hasPrev;
        float pushRamp, lastPushChange = -999f, shakeAmp, still, fingerSpeed, simTime, acc, driftAngle;
        float lastInput = -1f;
        float seedTurn, seedStrength, seedShake, seedTremor;
        readonly List<Sample> samples = new List<Sample>();

        const float Step = 1f / 120f;   // محاكاة ثابتة بغض النظر عن الفريمات

        public DrunkMover(WifiGameManager manager) { gm = manager; Reseed(); }

        static float Noise(float x, float y) => Mathf.Clamp01(Mathf.PerlinNoise(x, y));

        void Reseed()
        {
            seedTurn = Random.Range(0f, 1000f);
            seedStrength = Random.Range(0f, 1000f);
            seedShake = Random.Range(0f, 1000f);
            seedTremor = Random.Range(0f, 1000f);
            driftAngle = Random.Range(0f, Mathf.PI * 2f);
        }

        public void ResetTo(Vector2 p)
        {
            pos = basePos = p;
            push = Vector2.zero;
            pushActive = false; pushRamp = 0f; lastPushChange = -999f;
            shakeAmp = 0f; still = 0f;
            hasPrev = false; dragging = false; locked = false;
            InputEnabled = true;
            samples.Clear();
            acc = 0f;
            Reseed();
        }

        public void Lock(Vector2 at)
        {
            InputEnabled = false;
            locked = true;
            lockPos = at;
            dragging = false;
            samples.Clear();
        }

        Vector2 DelayedFinger(float now)
        {
            if (samples.Count == 0) return pos;
            float t = now - S.inputDelay;
            if (t <= samples[0].t) return samples[0].p;
            for (int i = samples.Count - 1; i > 0; i--)
            {
                var a = samples[i - 1];
                if (a.t <= t)
                {
                    var b = samples[i];
                    float span = b.t - a.t;
                    float u = Mathf.Clamp01(span > 1e-5f ? (t - a.t) / span : 1f);
                    return Vector2.Lerp(a.p, b.p, u);
                }
            }
            return samples[samples.Count - 1].p;
        }

        // pointer = موقع الإصبع نسبةً لمركز الهدف
        public void ReadInput(float now, bool down, Vector2 pointer)
        {
            bool pressed = InputEnabled && !locked && down;
            if (!pressed) { dragging = false; hasPrev = false; return; }

            if (!dragging)
            {
                dragging = true;
                grab = basePos - pointer;     // بتمسكه من أي مكان، ما بيقفز لتحت إصبعك
                push = Vector2.zero;
                samples.Clear();
            }

            samples.Add(new Sample { t = now, p = pointer + grab });
            while (samples.Count > 2 && samples[1].t < now - S.inputDelay - 0.1f) samples.RemoveAt(0);

            delayed = DelayedFinger(now);
            float dt = lastInput >= 0f ? Mathf.Max(1e-3f, now - lastInput) : 1f / 60f;
            lastInput = now;
            fingerSpeed = hasPrev ? (delayed - prevDelayed).magnitude / dt : 0f;
            prevDelayed = delayed;
            hasPrev = true;
        }

        public void Advance(float dt)
        {
            acc += dt;
            while (acc >= Step) { Simulate(Step); acc -= Step; }
        }

        Vector2 Noise2(float freq, float seed)
        {
            float t = simTime * freq;
            return new Vector2((Noise(t, seed) - 0.5f) * 2f, (Noise(seed + 31.7f, t) - 0.5f) * 2f);
        }

        void Simulate(float h)
        {
            simTime += h;

            if (locked)
            {
                float f = 1f - Mathf.Exp(-14f * h);
                basePos += (lockPos - basePos) * f;
            }
            else
            {
                // انجراف عشوائي: اتجاهه بيلف ببطء
                driftAngle += (Noise(simTime * 0.4f, seedTurn) - 0.5f) * 2f * S.driftTurnSpeed * Mathf.PI * h;
                float strength = S.driftSpeed * S.intensity *
                                 (1f - S.driftVariation + S.driftVariation * Noise(seedStrength, simTime * 0.3f));
                Vector2 drift = new Vector2(Mathf.Cos(driftAngle), Mathf.Sin(driftAngle)) * strength;

                // دفشة المركز: أول ما تدخل الهدف بيختار اتجاه عشوائي ثابت لحتى تطلع
                float dc = pos.magnitude;
                if (!pushActive && dc <= gm.winRadius)
                {
                    if (simTime - lastPushChange >= S.pushCooldown)
                    {
                        float a = Random.Range(0f, Mathf.PI * 2f);
                        pushDir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                        lastPushChange = simTime;
                    }
                    pushActive = true;
                    pushRamp = 0f;
                }
                else if (pushActive && dc > S.pushReleaseRadius)
                {
                    pushActive = false;
                }

                Vector2 p = Vector2.zero;
                if (pushActive)
                {
                    pushRamp = Mathf.Min(1f, pushRamp + h / S.pushRampTime);
                    p = pushDir * (S.pushSpeed * S.intensity * pushRamp * h);
                }

                if (dragging)
                {
                    // الدفشة بتزيح المكان اللي "بتأشّر" عليه، فلازم تضل تقاومها
                    push += p;
                    float f = 1f - Mathf.Exp(-S.followRate * h);   // لحاق ناعم بدون عطالة
                    basePos += (delayed + push - basePos) * f + drift * h;
                }
                else
                {
                    basePos += drift * (S.idleDriftScale * h) + p;
                }

                Vector2 hx = gm.Half(S.edgePadding * 0.4f);
                basePos.x = Mathf.Clamp(basePos.x, -hx.x, hx.x);
                basePos.y = Mathf.Clamp(basePos.y, -hx.y, hx.y);
            }

            // رجفة الإيد وقت المسك، وبتزيد كل ما وقفت إصبعك أكتر
            float stillTarget = dragging && fingerSpeed < S.stillSpeed ? 1f : 0f;
            still = Mathf.Clamp01(still + Mathf.Sign(stillTarget - still) * h / S.stillRampTime);
            float ampTarget = locked ? 0f : dragging ? 0.35f + 0.65f * still : 0f;
            shakeAmp += (ampTarget - shakeAmp) * (1f - Mathf.Exp(-4f * h));

            Vector2 sw = Noise2(S.holdShakeFrequency, seedShake);
            Vector2 tr = Noise2(S.tremorFrequency, seedTremor);
            float k = shakeAmp * S.intensity;
            pos = basePos + (sw * S.holdShake + tr * S.tremor) * k;
        }
    }
}
