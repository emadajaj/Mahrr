using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    private Vector3 offset;

    public float smoothSpeed = 5f;
    private void Start()
    {
        offset = transform.position - player.position;
    }
    /// <summary>Jump to the player right away (no smoothing), e.g. after a teleport.</summary>
    public void SnapToTarget()
    {
        transform.position = player.position + offset;
    }

    void LateUpdate()
    {
        Vector3 targetPosition = player.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }
}
