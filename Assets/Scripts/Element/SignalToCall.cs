using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SignalToCall : Element
{
    public override void ApplyElement()
    {
        PlayerStats.Instance.hasCalledHer += 1;
    }
}
