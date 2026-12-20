using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedicineToHerMother : Element
{
    public override void ApplyElement()
    {
        PlayerStats.Instance.BoughtAMedicineToHerMother = true;
    }
}
