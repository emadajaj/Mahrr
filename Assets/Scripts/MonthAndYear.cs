using UnityEngine;
using TMPro;

public class MonthYearTracker : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] private float monthsPerSecond = 0.75f;
    [SerializeField] private int startYear = 2016; 

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI dateText;
    [SerializeField] private TextMeshProUGUI YearText;

    private float totalMonthsElapsed;
    private float timeMultiplier = 1;
    public string date;
    public string year;
    public static MonthYearTracker Instance;
    [SerializeField] private TextMeshProUGUI MilitaryText;
    [SerializeField] private TextMeshProUGUI MilitaryTextYear;
    public RectTransform MilitaryPanel;

    public int currentYear;
    public int currentMonthNumber;


    private void Awake()
    {
        Instance = this;
    }

    /// <summary>Moves the date forward (e.g. 36 months for the sea crossing).</summary>
    public void AddMonths(float months)
    {
        totalMonthsElapsed += months;
    }

    // Optional: Remove this array if you just want numbers (e.g., "Month 1")
    private readonly string[] monthNames = {
        "كانون الثاني", "شباط", "آذار", "نيسان", "أيار", "حزيران",
        "تموز", "آب", "أيلول", "تشرين الأول", "تشرين الثاني", "كانون الأول"
    };

    void Update()
    {
        // 1. Advance time by 0.75 months per second
        totalMonthsElapsed += Time.deltaTime * monthsPerSecond * GameManager.Instance.MilitaryTimeScaleFactor;

        // 2. Convert to whole months
        int totalWholeMonths = Mathf.FloorToInt(totalMonthsElapsed);

        // 3. Calculate current year and month (0-11 index)
        int yearOffset = totalWholeMonths / 12;
        int monthIndex = totalWholeMonths % 12;

        currentYear = startYear + yearOffset;
        currentMonthNumber = monthIndex + 1; 

        if(currentYear == 2024 && currentMonthNumber == 12)
        {
            TextManager.Instace.DisplayText("اتحررت البلد");
        }

        if (currentYear == 2024 && currentMonthNumber == 10)
        {
            // Only if her area is the one that gets bombed.
            if (GameManager.Instance.neighborhoodFate == NeighborhoodFateType.Bombed
                && !PlayerStats.Instance.BoughtAHouseToHerFamily)
                GameManager.Instance.changeHerHouseToDamage();
        }

        // She turns 30 (12/2026): her father marries her to her cousin.
        if (currentYear > 2026 || (currentYear == 2026 && currentMonthNumber >= 12))
        {
            Endings.Show(PlayerStats.Instance.IsOutside ? EndingType.MarriedCousinOutside : EndingType.MarriedCousin);
        }
        // 4. Update the UI display
        if (dateText != null)
        {
            year = $"{currentYear}";
            date = $"{monthNames[monthIndex]}";
            dateText.text = date;
            YearText.text = year;

        }
        if (MilitaryText.isActiveAndEnabled)
        {
            MilitaryText.text = date;
            MilitaryTextYear.text = year;
        }
    }
}