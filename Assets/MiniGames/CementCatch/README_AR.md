# ميني غيم: لقّاط الشمينتو (مشهد منفصل)

اللاعب مكعب والكيس مكعب صغير. الميني غيم بتنفتح بمشهد مستقل اسمه **CementCatch**،
وبترجعك للعبة الأساسية بنفس المكان مع النتيجة.

## الملفات
```
MiniGames/
├─ Core/                          ← مشترك لكل الميني غيمز
│  ├─ MiniGameLoader.cs           فتح المشهد والرجوع مع النتيجة
│  └─ MiniGameTrigger.cs          نقطة بالعالم: الكريكتر يوقف جنبها ويكبس E
└─ CementCatch/
   ├─ CatchGameManager.cs         القواعد والإعدادات والأحداث
   ├─ CatchPlayer.cs              الحركة والتكديس والتبطيء
   ├─ CatchBag.cs                 نزول الكيس
   ├─ InputHelper.cs              التحكم
   ├─ Visuals.cs                  مكعب مؤقت أو الـ Prefab تبعك
   └─ Editor/CementCatchSceneBuilder.cs   بيعمل المشهد بكبسة
```

## الإعداد (مرة وحدة)
1. اسحب مجلد `MiniGames` لجوّا `Assets`. لازم يضل المسار `Assets/MiniGames`.
2. من القائمة فوق: **MiniGames ← Cement Catch ← Create Scene**.
   بيعمل `Assets/MiniGames/CementCatch/Scenes/CementCatch.unity` وبيضيفه للـ Build Settings لحاله.
3. تأكد إن مشهد لعبتك الأساسية كمان موجود بالـ Build Settings.

## تجربة الميني غيم لحالها
افتح المشهد CementCatch واضغط Play. زر BACK ما بيطلع هون لأنها مش مفتوحة من لعبتك.

## فتحها من لعبتك
**الطريقة 1: نقطة بالعالم (بدون كود)**
1. بمشهد لعبتك، اعمل GameObject وحط عليه Collider (أو Collider2D) وفعّل **Is Trigger**.
2. ضيف عليه **MiniGameTrigger** واكتب بخانة Mini Game Scene: `CementCatch`.
3. الكريكتر تبعك لازم يكون عليه Tag اسمه `Player`، وفيه Rigidbody (أو Rigidbody2D) مشان تشتغل الـ Trigger.
4. امشي لعندها واكبس **E**.

**الطريقة 2: من الكود**
```csharp
using MiniGames;

MiniGameLoader.Open("CementCatch");          // بيخبّي عالمك وبيرجعك لنفس المكان
// MiniGameLoader.Open("CementCatch", false); // بيسكّر مشهدك وبيرجع يحمّله من جديد
```

## استقبال النتيجة
```csharp
using MiniGames;
using UnityEngine;

public class Rewards : MonoBehaviour
{
    void OnEnable()  { MiniGameLoader.OnMiniGameFinished += Got; }
    void OnDisable() { MiniGameLoader.OnMiniGameFinished -= Got; }

    void Got(string game, int score)
    {
        Debug.Log(game + " : " + score);   // مثلاً: اعطي الكريكتر مصاري حسب النتيجة
    }
}
```
وبأي وقت فيك تقرأ `MiniGameLoader.LastScore` و `MiniGameLoader.LastMiniGame`.

## الرجوع
- بالواجهة التجريبية، بعد النهاية بيطلع زرّين: PLAY AGAIN و BACK.
- إذا بدك ترجع لحالها: فعّل `autoReturn` بالـ Inspector، وحدد `autoReturnDelay`.
- من واجهتك الخاصة: نادي `ReturnToHost()` على CatchGameManager.

## شو بيصير وقت الفتح (keepWorld = true)
كل الأوبجكتات بمشهدك بتنطفى مؤقتاً (الكاميرا، الكريكتر، الواجهة...)، والمشهد الجديد بينحمّل فوقه.
لما تخلص بينمسح مشهد الميني غيم، وبيرجع كل شي متل ما كان.
الأوبجكتات اللي عليها DontDestroyOnLoad ما بتنطفى.

## تركيب شكل لعبتك
افتح مشهد CementCatch، واختار أوبجكت **CementCatch**، وبالـ Inspector حط:
- **Player Visual Prefab**: شخصيتك، بحجم `playerSize`
- **Bag Visual Prefab**: الكيس، بحجم `bagSize`
