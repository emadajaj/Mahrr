using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedicineToHerMother : Element
{
    public override void ApplyElement()
    {
        PlayerStats.Instance.BoughtAMedicineToHerMother = true;
        // Secretly lowers the dowry by 2 or 3 gold (the bar doesn't show it).
        Player.Instance.LowerDowrySecretly(Random.value < 0.5f ? 2f : 3f);
    }
}
