using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassEvent : MonoBehaviour
{
    private bool hasTriggered;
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
