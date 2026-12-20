using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Goldsmith : Element
{
    public override void Spawn(float place)
    {

    }

    public override void ApplyElement()
    {
        Player.Instance.convertCurrencyToGold();
    }
}
