using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static Player Instance;
    public float currency => gold + syrianCurrency + dollars;
    private float gold;
    private float syrianCurrency;
    private float dollars;

    [SerializeField] private Image goldBar;
    [SerializeField] private Image dollarBar;
    [SerializeField] private Image syrianBar;
    [SerializeField] private float wholeDoury;
    [SerializeField] private float wholeDouryOutside;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        DisplayCurrency();
    }

    public void GainCurrency(currencyType type, float value)
    {
        switch (type)
        {
            case currencyType.Gold:
                gold += value;
                break;
            case currencyType.Dollars:
                dollars += value;
                break;
            case currencyType.Syrian:
                syrianCurrency += value;
                break;
        }

        DisplayCurrency();

    }

    private void DisplayCurrency()
    {
        goldBar.fillAmount = gold / wholeDoury;
        dollarBar.fillAmount = (dollars + gold) / wholeDoury;
        syrianBar.fillAmount = (syrianCurrency + dollars + gold) / wholeDoury;
    }
    public void convertCurrencyToGold()
    {
        gold += syrianCurrency + dollars;
        dollars = 0;
        syrianCurrency = 0;
        DisplayCurrency();
    }

    public bool StealAllDollars()
    {
        if (dollars == 0) return false;
        dollars = 0;
        DisplayCurrency();
        return true;
    }

    public void PayCurrency(float value)
    {
        if (syrianCurrency > value)
        {

            syrianCurrency -= value;
        }
        else
        {
            value -= syrianCurrency;
            syrianCurrency = 0;
            if (dollars > value)
            {
                dollars -= value;
            }
            else
            {
                value -= dollars;
                dollars = 0;
                gold -= value;
            }

        }
        DisplayCurrency();
    }
}
