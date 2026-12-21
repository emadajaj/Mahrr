using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassCheckPoint : PassEvent
{
    protected override bool IsCheckpoint => true;

    protected override void EventFunction()
    {
        bool stealMyDollars = Player.Instance.StealAllDollars();
        if(stealMyDollars)
            TextManager.Instace.DisplayText("صادروا الدولارات منك");
        else
            TextManager.Instace.DisplayText("ما معو دولارات مرقوه");
    }
}
