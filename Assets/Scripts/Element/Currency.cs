using UnityEngine;

public class Currency : Element
{
    [Tooltip("Money given (the jobs sheet, column العائد).")]
    [SerializeField] private float value;
    [Tooltip("For a range like \"2 ~ 4 D\": the most it can give (0 = always value).")]
    [SerializeField] private float maxValue;
    [SerializeField] private currencyType type;
    [Tooltip("Show the amount under the name on the label.")]
    [SerializeField] private bool showAmount = true;

    private float minShown, maxShown;

    private void Awake()
    {
        minShown = value;
        maxShown = Mathf.Max(value, maxValue);
        if (maxValue > value) value = Mathf.Round(Random.Range(value, maxValue) * 2f) / 2f; // e.g. 2, 2.5 ... 4
    }

    private currencyType PaidIn =>
        PlayerStats.Instance != null && PlayerStats.Instance.IsOutside ? currencyType.Dollars : type;

    // Name on the first line, what it gives on the second (like the UI reference).
    protected override string TextUnderElement
    {
        get
        {
            string name = base.TextUnderElement;
            if (!showAmount) return name;
            string amount = maxShown > minShown ? $"{minShown:0.#} - {maxShown:0.#}" : $"{minShown:0.#}";
            string unit = PaidIn == currencyType.Dollars ? "دولار" : PaidIn == currencyType.Gold ? "دهب" : "ليرة";
            return name + "\n" + amount + " " + unit;
        }
    }

    public override void Spawn(float place)
    {
        base.Spawn(place);
        if (type != currencyType.Syrian) return;
        SetValueForSyrianCurrency(place);
    }

    private void SetValueForSyrianCurrency(float place)
    {
        //if (place < 0.3) value = 2;
        //else if (place < 0.4) value = 0.8f;
        //else if (place < 0.6) value = 0.36f;
        //else if (place < 0.75) value = 0.2f;
        //else if (place < 0.9) value = 0.03f;
        //else value = 0.001f;
    }

    public override void ApplyElement()
    {
        // Outside the country every payout is in dollars.
        Player.Instance.GainCurrency(PaidIn, value);
    }
}
public enum currencyType
{
    Syrian, Dollars, Gold
}
