using System.Collections;
using UnityEngine;

/// <summary>
/// A checkpoint closing the road: the player can't pass (Blocks is a solid collider)
/// until they pay, or wait waitSeconds.
/// </summary>
public class RoadBlocked : Element
{
    [SerializeField] private Collider2D Blocks;
    [SerializeField] private float waitSeconds = 10f;
    [SerializeField] private string textWhenWaited = "استنيت: زعل عليك ومرقك";

    private Coroutine waitRoutine;

    private void Awake()
    {
        // The block must be solid (not a trigger) to stop the player.
        if (Blocks != null) Blocks.isTrigger = false;
        BarrierArt.Apply(gameObject);
    }

    // The checkpoint stays on the road after it opens.
    protected override void OnActionDone() { }
    protected override bool RemoveWhenPassed => false;

    public override void onTriggerFirst()
    {
        waitRoutine = StartCoroutine(waitToOpen());
    }

    IEnumerator waitToOpen()
    {
        yield return new WaitForSeconds(waitSeconds);
        waitRoutine = null;
        if (Blocks == null) yield break; // already paid
        Open();
        TextManager.Instace.DisplayText(textWhenWaited);
        actionTaken = true;
        if (elementText != null) Destroy(elementText.gameObject); // open now: the picture stays
    }

    public override void ApplyElement()
    {
        if (waitRoutine != null) StopCoroutine(waitRoutine);
        Open();
    }

    private void Open()
    {
        if (Blocks != null) Destroy(Blocks.gameObject);
        Blocks = null;
    }
}
