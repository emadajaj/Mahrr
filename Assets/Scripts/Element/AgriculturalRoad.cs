using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AgriculturalRoad : Element
{
    public override void ApplyElement()
    {
        PlayerStats.Instance.SkipCheckpoint = true;
    }
}
