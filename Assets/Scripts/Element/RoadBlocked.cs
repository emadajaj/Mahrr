using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadBlocked : Element
{
    [SerializeField] private Collider2D Blocks;
    public override void onTriggerFirst()
    {
        StartCoroutine(waitToOpen());
    }

    IEnumerator waitToOpen()
    {
        float x = Random.Range(3f , 6f);
        yield return new WaitForSeconds(x);
        Destroy(Blocks.gameObject);
        TextManager.Instace.DisplayText("استنيت: زعل عليك ومرقك");
        Destroy(this.gameObject);
    }

    public override void ApplyElement()
    {
        Destroy(Blocks.gameObject);
    }
}
