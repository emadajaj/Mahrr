using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseToHerFamily : Element
{
    public override void ApplyElement()
    {
        PlayerStats.Instance.BoughtAHouseToHerFamily = true;
        GameManager.Instance.changeHerHouseToIntact();
    }
}
