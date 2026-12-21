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
            TextManager.Instace.DisplayText(string.IsNullOrWhiteSpace(passMessege) ? "معك تأجيل الحاجز مرقك" : passMessege);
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

        // Taken to the army: the player can't move left or right until the fast date is over.
        PlayerMovements movement = Player.Instance != null ? Player.Instance.GetComponent<PlayerMovements>() : null;
        if (movement != null) movement.enabled = false;

        yield return new WaitForSeconds(duration);

        // Back on the road, unless the game ended meanwhile (e.g. the date reached 12/2026).
        if (movement != null && !Player.Instance.IsDead && !Player.Instance.Frozen) movement.enabled = true;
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
