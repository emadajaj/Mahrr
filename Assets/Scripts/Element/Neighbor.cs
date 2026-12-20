using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Neighbor : Element
{
    public override void ApplyElement()
    {
        PlayerStats.Instance.AskedHerNeighbor = true;
    }
}
