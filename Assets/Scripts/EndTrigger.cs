using System.Collections;
using UnityEngine;

/// <summary>
/// On her house at the end of the road (inside the country): when the player arrives,
/// he stops at her door with her house on screen and a message, then the ending is shown.
/// </summary>
public class EndTrigger : MonoBehaviour
{
    [SerializeField] private string arrivedText = "وصلت لبيتها!";
    [Tooltip("Seconds the player stands at her house before the ending screen.")]
    [SerializeField] private float secondsAtTheDoor = 2.5f;

    private bool arrived;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (arrived || !collision.TryGetComponent<Player>(out Player player)) return;
        if (PlayerStats.Instance.IsOutside || player.IsDead || player.Frozen) return;
        arrived = true;
        Debug.Log("[EndTrigger] Arrived at her house");
        StartCoroutine(Arrive(player));
    }

    private IEnumerator Arrive(Player player)
    {
        player.StopForEnding(); // no more walking, bombs or time
        if (TextManager.Instace != null) TextManager.Instace.DisplayText(arrivedText);
        yield return new WaitForSeconds(secondsAtTheDoor);
        Endings.Show(Endings.DecideInside());
    }
}
