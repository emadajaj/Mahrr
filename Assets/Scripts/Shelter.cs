using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Shelter : MonoBehaviour
{
    private PlayerMovements trackedPlayer;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerMovements player)) return;

        trackedPlayer = player;

        float move = player.HorizontalInput;
        if (Mathf.Approximately(move, 0f)) return;

        bool movingBackward = (move * player.FacingDirection) < 0f;
        Debug.Log($"Enter Shelter | move={move}, facing={player.FacingDirection}, movingBackward={movingBackward}, isBent={player.IsBent}");

        if (movingBackward && !player.IsBent)
            player.Bend();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerMovements player)) return;

        trackedPlayer = player;

        float move = player.HorizontalInput;
        if (Mathf.Approximately(move, 0f)) return;

        if (player.CanUnbend)
            player.Unbend();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerMovements player)) return;

        if (player == trackedPlayer)
        {
            if (player.CanUnbend)
                player.Unbend();

            trackedPlayer = null;
        }
    }
}