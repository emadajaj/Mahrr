using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MilitaryCheckpoint : PassEvent
{
    protected override bool IsCheckpoint => true;

    [SerializeField] private string passMessege;
    [SerializeField] private float speedUpFactor;
    [SerializeField] private float duration;
    protected override void EventFunction()
    {
        if (PlayerStats.Instance.HavePostponment)
        {
            TextManager.Instace.DisplayText(passMessege);
        }else if (PlayerStats.Instance.SkipCheckpoint)
        {
            TextManager.Instace.DisplayText(" ");
        }
        else
        {
            InMilitary();
        }
    }

    private IEnumerator SpeedUpInMilitary()
    {
        GameManager.Instance.MilitaryTimeScaleFactor = speedUpFactor;
        MonthYearTracker.Instance.MilitaryPanel.gameObject.SetActive(true);

        yield return new WaitForSeconds(duration);

        GameManager.Instance.MilitaryTimeScaleFactor = 1f;
        Bombing.Instance.stopBombing = false;
        MonthYearTracker.Instance.MilitaryPanel.gameObject.SetActive(false);
    }
    public void InMilitary()
    {
        Bombing.Instance.stopBombing = true;
        StartCoroutine(SpeedUpInMilitary());

    }
}
