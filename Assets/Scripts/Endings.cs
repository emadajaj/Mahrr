using System.Collections.Generic;
using RTLTMPro;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Every way the game can end (the "النهايات" sheet).</summary>
public enum EndingType
{
    // Inside the country (her house)
    Wedding,            // collected the dowry
    FamilyMember,       // a bit less, but helped with the house or the medicine
    Lucky,              // arrived on liberation month (12/2024)
    HasNotCalled,       // never called her
    HerHouseBombed,     // after 10/2024 without the safe house
    Moved,              // they moved and he didn't ask the neighbor
    Refused,            // not enough dowry
    MarriedCousin,      // she turned 30 (12/2026)

    // Outside the country (Skype call)
    OnlineEngagement,
    ChangedAccount,     // called her less than twice
    HerHouseBombedOutside,
    RefusedOutside,
    MarriedCousinOutside,

    // At sea
    ThrownIntoSea,
    Drowned,
}

[System.Serializable]
public class EndingData
{
    public EndingType type;
    public bool happy;
    [Tooltip("Short title (column C).")]
    public string title;
    [Tooltip("What is said (column F). Empty = no text.")]
    [TextArea] public string line;
    [Tooltip("Narrator text (column G).")]
    [TextArea] public string narrator;
    [Tooltip("Optional picture for this ending.")]
    public Sprite image;

    public EndingData() { }

    public EndingData(EndingType type, bool happy, string title, string line, string narrator)
    {
        this.type = type; this.happy = happy; this.title = title; this.line = line; this.narrator = narrator;
    }
}

/// <summary>
/// Shows the ending screen and stops the game. Texts come from the endings sheet and can be edited
/// (and pictures added) in the Inspector.
/// </summary>
public class Endings : MonoBehaviour
{
    public static Endings Instance;

    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private string restartHint = "اضغط R لتلعب من جديد";
    [SerializeField] private List<EndingData> endings = Defaults();

    public bool HasEnded { get; private set; }
    public EndingType? Current { get; private set; }

    private GameObject screen;

    // The picture of each ending (Drive "endings" folder, in Resources/Endings).
    // Each picture is named after its row in the endings sheet ("النهايات"), starting from row 2;
    // one picture can serve two rows (e.g. 6.7 = rows 6 and 7).
    private static readonly Dictionary<EndingType, string> PictureBySheetRow = new Dictionary<EndingType, string>
    {
        { EndingType.Wedding, "2" },                 // row 2: عرس بالبلد
        { EndingType.OnlineEngagement, "3" },        // row 3: كتب كتاب أونلاين
        { EndingType.FamilyMember, "4" },            // row 4: صرت من أهل البيت
        { EndingType.Lucky, "5" },                   // row 5: أبوك عطاك ياها لأنو اتحررت البلد
        { EndingType.MarriedCousin, "6.7" },         // row 6: جوزها لابن عمها (جوا البلد)
        { EndingType.MarriedCousinOutside, "6.7" },  // row 7: جوزها لابن عمها (برا البلد)
        { EndingType.HasNotCalled, "8" },            // row 8: اتجوزت ونسيتك (جوا البلد)
        { EndingType.ChangedAccount, "9" },          // row 9: اتجوزت ونسيتك (برا البلد)
        { EndingType.HerHouseBombed, "10.11" },      // row 10: انقصف بيتها وماتت (جوا البلد)
        { EndingType.HerHouseBombedOutside, "10.11" },// row 11: انقصف بيتها وماتت (برا البلد)
        { EndingType.Moved, "12" },                  // row 12: انتقلت وما بيعرف عنوانها
        { EndingType.ThrownIntoSea, "13" },          // row 13: المهرب زتك من القارب
        { EndingType.Drowned, "14" },                // row 14: وقعت من القارب وغرقت
        { EndingType.Refused, "15.16" },             // row 15: ما معك مهر كفاية (جوا البلد)
        { EndingType.RefusedOutside, "15.16" },      // row 16: ما معك مهر كفاية (برا البلد)
    };

    private static Sprite PictureFor(EndingData data)
    {
        if (data.image != null) return data.image; // set by hand in the Inspector
        return PictureBySheetRow.TryGetValue(data.type, out string name) ? Resources.Load<Sprite>("Endings/" + name) : null;
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (HasEnded && Input.GetKeyDown(KeyCode.R))
            GameRestart.Restart();
    }

    /// <summary>Static helper: shows the ending if an Endings component is in the scene.</summary>
    public static void Show(EndingType type)
    {
        if (Instance != null) Instance.ShowEnding(type);
        else Debug.LogWarning("No Endings component in the scene. Ending: " + type);
    }

    public void ShowEnding(EndingType type)
    {
        if (HasEnded) return;
        HasEnded = true;
        Current = type;

        EndingData data = endings.Find(e => e.type == type) ?? Defaults().Find(e => e.type == type);
        if (Player.Instance != null) Player.Instance.StopForEnding();
        BuildScreen(data);
    }

    private void BuildScreen(EndingData data)
    {
        if (font == null && Player.Instance != null) font = Player.Instance.UIFont;

        var canvasGo = new GameObject("Ending", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        screen = new GameObject("Ending Screen", typeof(RectTransform), typeof(Image));
        screen.transform.SetParent(canvas.transform, false);
        Stretch((RectTransform)screen.transform);
        Sprite picture = PictureFor(data);
        screen.GetComponent<Image>().color = new Color(0f, 0f, 0f, picture != null ? 1f : 0.85f);

        float y = 330f;
        if (picture != null)
        {
            // The picture already has the ending's words on it: show it whole, at its own size (1920x1080),
            // with only the restart hint under it.
            var img = new GameObject("Picture " + picture.name, typeof(RectTransform), typeof(Image));
            img.transform.SetParent(screen.transform, false);
            var prt = (RectTransform)img.transform;
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = picture.rect.size;
            var image = img.GetComponent<Image>();
            image.sprite = picture;
            image.preserveAspect = true;
            image.raycastTarget = false;
            y = -480f;
            AddText(restartHint, 36f, new Color(1f, 1f, 1f, 0.6f), ref y, 60f);
            return;
        }

        Color titleColor = data.happy ? new Color(1f, 0.85f, 0.35f) : new Color(1f, 0.55f, 0.55f);
        AddText(data.title, 90f, titleColor, ref y, 130f);
        if (!string.IsNullOrWhiteSpace(data.line)) AddText("«" + data.line + "»", 54f, Color.white, ref y, 160f);
        if (!string.IsNullOrWhiteSpace(data.narrator)) AddText(data.narrator, 44f, new Color(0.85f, 0.85f, 0.85f), ref y, 150f);
        y = Mathf.Min(y, -420f);
        AddText(restartHint, 36f, new Color(1f, 1f, 1f, 0.6f), ref y, 60f);
    }

    private void AddText(string message, float size, Color color, ref float y, float height)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(screen.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1600f, height);
        rt.anchoredPosition = new Vector2(0f, y);
        y -= height + 20f;

        var text = go.AddComponent<RTLTextMeshPro>();
        if (font != null) text.font = font;
        text.fontSize = size;
        text.enableWordWrapping = true;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.text = message;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    // ---------- Deciding ----------

    private static int Year => MonthYearTracker.Instance != null ? MonthYearTracker.Instance.currentYear : 2016;
    private static int Month => MonthYearTracker.Instance != null ? MonthYearTracker.Instance.currentMonthNumber : 1;
    private static bool After(int year, int month) => Year > year || (Year == year && Month > month);

    /// <summary>Arriving at her house (inside the country).</summary>
    public static EndingType DecideInside()
    {
        var stats = PlayerStats.Instance;
        var fate = GameManager.Instance.neighborhoodFate;

        if (fate == NeighborhoodFateType.Bombed && !stats.BoughtAHouseToHerFamily && After(2024, 10))
            return EndingType.HerHouseBombed;
        if (fate == NeighborhoodFateType.Dicplaced && !stats.AskedHerNeighbor && !stats.knowTheNewHouse)
            return EndingType.Moved;
        if (Year == 2024 && Month == 12)
            return EndingType.Lucky;
        if (stats.hasCalledHer < 1)
            return EndingType.HasNotCalled;

        float money = Player.Instance.currency;
        if (money >= Player.Instance.RequiredDowry)
            return EndingType.Wedding;
        if (money >= 5f && (stats.BoughtAHouseToHerFamily || stats.BoughtAMedicineToHerMother))
            return EndingType.FamilyMember;
        return EndingType.Refused;
    }

    /// <summary>The Skype call at the end of the road outside the country.</summary>
    public static EndingType DecideOutside()
    {
        var stats = PlayerStats.Instance;
        var fate = GameManager.Instance.neighborhoodFate;

        if (fate == NeighborhoodFateType.Bombed && !stats.BoughtAHouseToHerFamily && After(2024, 12))
            return EndingType.HerHouseBombedOutside;
        if (stats.hasCalledHer < 2)
            return EndingType.ChangedAccount;
        if (Player.Instance.currency >= Player.Instance.RequiredDowry)
            return EndingType.OnlineEngagement;
        return EndingType.RefusedOutside;
    }

    private static List<EndingData> Defaults() => new List<EndingData>
    {
        new EndingData(EndingType.Wedding, true, "عرس بالبلد",
            "مبروووك أخدت حب حياتك بعرق جبينك", "جمعت ال 8 ليرات وحققت المطلوب"),
        new EndingData(EndingType.FamilyMember, true, "صرت من أهل البيت",
            "مبارك يا عمي , نحنا ما بهمنا المهر نحنا شاريين رجال", "وقفت معاهم بالشدة ولقوك لما احتاجوك , مبارك يا عريس"),
        new EndingData(EndingType.Lucky, true, "أبوها عطاك ياها لأنو اتحررت البلد",
            "عمي ح خلي الفرحة فرحتين ما بدنا مهر", "وصلت بيوم التحرير الكل فرحان شو ما جمعت ما عاد يهم مبروك يا عريس و تصرف الليرات بالهنا"),
        new EndingData(EndingType.HasNotCalled, false, "اتجوزت وصار عندها ولد ونسيتك",
            "لو اتصلت مرة بس كنت خليت عندي امل أنو استناك , ماما سلم على عمو", "كان لازم تدقلها لحتى تضل متذكرتك"),
        new EndingData(EndingType.HerHouseBombed, false, "انقصف بيتها وماتت",
            "", "ماتت وهي عم تحاول تهرب من القصف , كان لازم تستأجر البيت الأمن"),
        new EndingData(EndingType.Moved, false, "انتقلت وما بتعرف عنوانها",
            "وين راحت ؟", "غيرو بيتهم وانت ما سألت الجارة , مافي أي طريقة توصلها هلق راحت عليك"),
        new EndingData(EndingType.Refused, false, "وصلت وما معك مهر كفاية",
            "بنتي مو صدقة، بس تصير رجال تعال", "ما جمعت مهر كافي للأسف..."),
        new EndingData(EndingType.MarriedCousin, false, "أبوها جوزها لابن عمها",
            "راح الوقت عليك وطارت من ايدك", "صار عمرها 30 و الشرط يلي حاطو ابوها نفذو , الله يعوضك"),

        new EndingData(EndingType.OnlineEngagement, true, "كتب كتاب أونلاين",
            "طلعت قد كلمتك وطلبت ايديها وانت بأبعد قارة", "جمعت ال 10 ليرات وحققت المطلوب"),
        new EndingData(EndingType.ChangedAccount, false, "اتجوزت وصار عندها ولد ونسيتك",
            "", "غيرت حسابها وما عاد فيك تصللها , كان لازم تضل عم تحاكيها لتعرف كل جديد عنها"),
        new EndingData(EndingType.HerHouseBombedOutside, false, "انقصف بيتها وماتت",
            "كلشي كنت عم تعملو راح , الله يرحمها", "ماتت وهي عم تحاول تهرب من القصف , كان لازم تستأجر البيت الأمن"),
        new EndingData(EndingType.RefusedOutside, false, "وصلت وما معك مهر كفاية",
            "بنتي مو صدقة، بس تصير رجال تعال", "ما جمعت مهر كافي للأسف..."),
        new EndingData(EndingType.MarriedCousinOutside, false, "أبوها جوزها لابن عمها",
            "راح الوقت عليك وطارت من ايدك", "صار عمرها 30 و الشرط يلي حاطو ابوها نفذو , الله يعوضك"),

        new EndingData(EndingType.ThrownIntoSea, false, "المهرب زتك من القارب وغرقت",
            "", "طلع المهرب ابن حرام وطلب 3 دهبات ولأنو ما معك زتك بالبحر"),
        new EndingData(EndingType.Drowned, false, "وقعت من القارب وغرقت",
            "ما قدرت تتوازن ووقعت من القارب وغرقت", "وصل بس 10 عايشين من يلي كانو معك ع البلم وانت للاسف مو منهم"),
    };
}
