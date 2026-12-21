using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassEvent : MonoBehaviour
{
    private bool hasTriggered;

    /// <summary>Checkpoints show the barrier pictures from Drive (see <see cref="BarrierArt"/>).</summary>
    protected virtual bool IsCheckpoint => false;

    protected virtual void Awake()
    {
        if (IsCheckpoint) BarrierArt.Apply(gameObject);
    }
    protected virtual void EventFunction()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;
        if (collision.TryGetComponent<Player>(out Player player))
        {
            EventFunction();
            hasTriggered = true;
        }
    }
}
