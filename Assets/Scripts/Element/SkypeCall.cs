using UnityEngine;

/// <summary>
/// The last element outside the country (his home and computer): the video call with her.
/// Picks the outside ending from the endings sheet, like EndTrigger does inside.
/// </summary>
public class SkypeCall : Element
{
    protected override bool ShowTextWhenDone => false;

    public override void ApplyElement()
    {
        Endings.Show(Endings.DecideOutside());
    }
}
