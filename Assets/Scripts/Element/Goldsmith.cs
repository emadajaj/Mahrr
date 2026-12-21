using UnityEngine;

/// <summary>The goldsmith shop: open until the player changes money to gold, then it stays there closed.</summary>
public class Goldsmith : Element
{
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;
    [Tooltip("Only a sign that this is the goldsmith (Drive: صرة ذهب ( ورثة )), on the ground. Gives no money.")]
    [SerializeField] private Sprite goldBagSprite;

    private void Awake()
    {
        if (goldBagSprite == null) return;
        var bag = new GameObject("Gold Bag (sign)");
        bag.transform.SetParent(transform, false);
        bag.transform.localPosition = Vector3.zero; // its pivot puts it on the ground under the shop
        var sr = bag.AddComponent<SpriteRenderer>();
        sr.sprite = goldBagSprite;
        sr.sortingOrder = -1; // in front of the shop, behind the player
    }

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
