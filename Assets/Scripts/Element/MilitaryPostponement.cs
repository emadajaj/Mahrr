using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MilitaryPostponement : Element
{
    [SerializeField] private float problabilityTheEmployeeIsAbsent;
    private bool employeeIsAbsent;
    //[SerializeField] private float durationForEmployee;
    

    public override void Spawn(float place)
    {
        float x = Random.Range(0f ,1f);
        if (x > problabilityTheEmployeeIsAbsent) return;
        employeeIsAbsent = true;
        SpawnElements.Instance.SpawnAgriculturalRoad();
        

    }

    public override void onTriggerFirst()
    {
        if(employeeIsAbsent)
        StartCoroutine(waitForEmploee());
    }
    public override void ApplyElement()
    {
        PlayerStats.Instance.HavePostponment = true;
    }

    private IEnumerator waitForEmploee()
    {
        elementText.SetText("الموظف مو هون");
        deactivateTemporary = true;
        float timeToReturn = Random.Range(3f, 6f);
        yield return new WaitForSeconds(timeToReturn);
        elementText.SetText("رجع الموظف");
        deactivateTemporary = false;
    }
}
