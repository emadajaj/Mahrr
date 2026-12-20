using UnityEngine;

public class Currency : Element
{
    [SerializeField] private float value;
    [SerializeField] private currencyType type;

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
        Player.Instance.GainCurrency(type, value);
    }
}
public enum currencyType
{
    Syrian, Dollars, Gold
}
