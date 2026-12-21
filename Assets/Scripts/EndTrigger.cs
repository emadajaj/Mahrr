using UnityEngine;

/// <summary>
/// On her house at the end of the road (inside the country): when the player arrives,
/// picks the ending from the endings sheet and shows it.
/// </summary>
public class EndTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.TryGetComponent<Player>(out Player player)) return;
        if (PlayerStats.Instance.IsOutside) return;
        Endings.Show(Endings.DecideInside());
    }
}
