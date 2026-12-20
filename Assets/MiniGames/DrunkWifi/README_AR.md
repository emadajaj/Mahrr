# ميني غيم: Drunk Wi-Fi (مشهد منفصل)

اسحب المؤشر لعند الهدف بالنص، وثبّته عليه 3 ثواني خلال 10 ثواني.
المؤشر بيتأخر عن إصبعك، وبينجرف لحاله، وبيرجف وانت ماسكه. وأول ما يوصل للهدف بتطلع دفشة باتجاه عشوائي بتحاول تطلّعه.

المؤشر مكعب، والهدف دائرة مسطّحة، وحلقة التقدّم مكعبات صغيرة.

## الملفات
```
MiniGames/DrunkWifi/
├─ WifiGameManager.cs     القواعد، المؤقت، التقدّم، الأحداث، الواجهة، كل الإعدادات
├─ DrunkMover.cs          الحركة السكرانة (تأخير، انجراف، رجفة، دفشة المركز)
├─ InputHelper.cs         الإصبع والماوس، للنظام القديم والجديد
├─ Visuals.cs             الأشكال المؤقتة أو الـ Prefab تبعك
└─ Editor/DrunkWifiSceneBuilder.cs
```
بتحتاج مجلد `MiniGames/Core` اللي أخدته مع لقّاط الشمينتو (MiniGameLoader و MiniGameTrigger).

## الإعداد (مرة وحدة)
1. حط مجلد `DrunkWifi` جوّا `Assets/MiniGames/`، جنب `Core` و `CementCatch`.
2. من القائمة: **MiniGames ← Drunk Wi-Fi ← Create Scene**.
   بيعمل `Assets/MiniGames/DrunkWifi/Scenes/DrunkWifi.unity` وبيضيفه للـ Build Settings.

## تجربتها لحالها
افتح مشهد DrunkWifi واضغط Play. بتتحكم بالماوس (اسحب) أو بالإصبع.
اللعبة مصممة لشاشة طولية (1080×1920). جرّبها بالـ Game View على نسبة 9:16.

## فتحها من لعبتك
```csharp
MiniGames.MiniGameLoader.Open("DrunkWifi");
```
أو بـ `MiniGameTrigger` واكتب بخانة المشهد: `DrunkWifi`.

## النتيجة
بترجع **نسبة الإشارة من 0 لـ 100**:
- `100` يعني ربح (CONNECTED)
- أقل من 100 يعني خلص الوقت، والرقم هو النسبة اللي وصلها

```csharp
MiniGameLoader.OnMiniGameFinished += (game, score) =>
{
    if (game == "DrunkWifi" && score == 100) { /* ربح */ }
};
```

## أحداث الـ Inspector
`onGameStarted`، `onProgressChanged(0..1)`، `onWon`، `onLost`، `onGameFinished(0..100)`

## قيم بتقرأها لواجهتك الخاصة
`CurrentState`، `TimeLeft`، `Progress`، `Slips`، `IsInside`، `Distance`، `Strength` (قوة الإشارة 0..1 حسب البعد)، `Score`.
وفيك تلغي الواجهة التجريبية بـ `useBuiltInUI = false`.

## تركيب شكل لعبتك
- **Player Visual Prefab**: أيقونة الواي فاي تبعك (بتنحط بدل المكعب)
- **Target Visual Prefab**: الهدف (بينحط بدل الدائرة)
- إذا بدك أيقونتك تتغيّر حسب قوة الإشارة، اقرأ `Strength` من سكربت عليها.
- `showProgressRing = false` إذا بدك تعمل حلقة التقدّم بنفسك (اقرأ `Progress`).

## الصعوبة
- تحت **Rules**: `timeLimit`، `holdDuration`، `winRadius`، `decayRate`
- تحت **Drunk movement**: كل قيم الحركة، و `intensity` بيكبّر أو بيصغّر الصعوبة كلها مرة وحدة.
