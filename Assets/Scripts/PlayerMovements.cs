using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerMovements : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int facingDirection = 1; // 1 = facing right (forward), -1 = facing left

    [Header("Bend Animation")]
    [SerializeField] private float bendDuration = 0.2f;
    [SerializeField] private int bendSteps = 4;

    public event Action ActionPressed;
    public Shelter shelterPrefabe;

    public float HorizontalInput { get; private set; }
    public float VelocityX => HorizontalInput * moveSpeed;
    public int FacingDirection => facingDirection;
    public bool IsBent { get; private set; }
    public bool IsBendComplete { get; private set; }
    public bool CanUnbend => IsBent && IsBendComplete;

    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private Vector2 standingSize;
    private Vector2 standingOffset;
    private Vector3 standingScale;
    private Coroutine animRoutine;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        standingSize = boxCollider.size;
        standingOffset = boxCollider.offset;
        standingScale = transform.localScale;

        spriteRenderer.flipX = facingDirection < 0;
    }

    private void Update()
    {
        float input = 0f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input -= 1f;

        HorizontalInput = input;

        transform.position += Vector3.right * HorizontalInput * moveSpeed * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            TakeAction();
        }
    }

    public void SetFacingDirection(int direction)
    {
        if (direction == 0) return;
        facingDirection = direction > 0 ? 1 : -1;
        spriteRenderer.flipX = facingDirection < 0;
    }

    public void TakeAction()
    {
        ActionPressed?.Invoke();
    }

    public void Bend()
    {
        if (IsBent) return;
        IsBent = true;
        IsBendComplete = false;

        if (animRoutine != null) StopCoroutine(animRoutine);
        animRoutine = StartCoroutine(PlayBendRoutine(true));
    }

    public void Unbend()
    {
        if (!CanUnbend) return;
        IsBent = false;
        IsBendComplete = false;

        if (animRoutine != null) StopCoroutine(animRoutine);
        animRoutine = StartCoroutine(PlayBendRoutine(false));
    }

    private IEnumerator PlayBendRoutine(bool bendingDown)
    {
        int steps = Mathf.Max(bendSteps, 1);
        float stepDuration = bendDuration / steps;

        Vector2 startSize = boxCollider.size;
        Vector2 targetSize = bendingDown
            ? new Vector2(standingSize.x, standingSize.y * 0.5f)
            : standingSize;

        float startScaleY = transform.localScale.y;
        float targetScaleY = bendingDown
            ? standingScale.y * 0.5f
            : standingScale.y;

        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;

            boxCollider.size = Vector2.Lerp(startSize, targetSize, t);
            AnchorColliderBottom();

            float scaleY = Mathf.Lerp(startScaleY, targetScaleY, t);
            transform.localScale = new Vector3(standingScale.x, scaleY, standingScale.z);

            yield return new WaitForSeconds(stepDuration);
        }

        boxCollider.size = targetSize;
        AnchorColliderBottom();
        transform.localScale = new Vector3(standingScale.x, targetScaleY, standingScale.z);

        if (bendingDown)
            IsBendComplete = true;

        animRoutine = null;
    }

    private void AnchorColliderBottom()
    {
        float standingBottom = standingOffset.y - (standingSize.y * 0.5f);
        float newCenterY = standingBottom + (boxCollider.size.y * 0.5f);
        boxCollider.offset = new Vector2(standingOffset.x, newCenterY);
    }
}