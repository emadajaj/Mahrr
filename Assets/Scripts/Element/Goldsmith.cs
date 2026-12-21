using UnityEngine;

/// <summary>The goldsmith shop: open until the player changes money to gold, then it stays there closed.</summary>
public class Goldsmith : Element
{
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;

    protected override bool RemoveWhenPassed => false;

    public override void Spawn(float place)
    {
        if (openSprite != null) GetComponent<SpriteRenderer>().sprite = openSprite;
    }

    public override void ApplyElement()
    {
        Player.Instance.convertCurrencyToGold();
    }

    protected override void OnActionDone()
    {
        // Stays on the street, with the lights off.
        if (closedSprite != null) GetComponent<SpriteRenderer>().sprite = closedSprite;
        else base.OnActionDone();
    }
}
