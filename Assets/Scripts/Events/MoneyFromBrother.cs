using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoneyFromBrother : PassEvent
{
    protected override void EventFunction()
    {
        SpawnElements.Instance.SpawnMoneyFromBrother();
    }
}
