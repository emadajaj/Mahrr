using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HerNeighbor : Element
{
    public override void ApplyElement()
    {
        PlayerStats.Instance.knowTheNewHouse = true;
        GameManager.Instance.changeHerHouseToIntact();
    }
}
