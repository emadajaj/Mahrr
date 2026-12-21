using System;
using System.Collections;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerMovements : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int facingDirection = 1; // 1 = facing right (forward), -1 = facing left

    [Header("Sprite Animation")]
    [Tooltip("Running frames. Leave empty to load from Resources/Player/Run.")]
    [SerializeField] private Sprite[] runFrames;
    [Tooltip("Bending down frames. Leave empty to load from Resources/Player/Down.")]
    [SerializeField] private Sprite[] downFrames;
    [Tooltip("Getting up frames. Leave empty to load from Resources/Player/Up.")]
    [SerializeField] private Sprite[] upFrames;
    [Tooltip("Sprite shown while standing still. Defaults to the first bending-down frame (standing pose).")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private float runFps = 30f;
    [SerializeField] private float bendFps = 30f;

    [Header("Bend")]
    [Tooltip("Collider height while bent, as a fraction of the standing height. The bottom stays on the ground.")]
    [Range(0.1f, 1f)] [SerializeField] private float bentHeightRatio = 0.7f;
    [Tooltip("Quick bend when walking back into a shelter (like before the animation), and when there are no bend frames.")]
    [SerializeField] private float bendDuration = 0.2f;

    public event Action ActionPressed;
    public Shelter shelterPrefabe;

    public float HorizontalInput { get; private set; }
    public float VelocityX => HorizontalInput * moveSpeed;
    public float MoveSpeed => moveSpeed;
    public int FacingDirection => facingDirection;
    public bool IsBent { get; private set; }
    public bool IsBendComplete { get; private set; }
    public bool CanUnbend => IsBent && IsBendComplete;
    /// <summary>True while bent to pick up an element: any movement makes the player stand up.</summary>
    public bool IsBentForPickup { get; private set; }

    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private Vector2 standingSize;
    private Vector2 standingOffset;
    private Coroutine animRoutine;
    private bool quickBend; // shelter bend (quick) vs pickup bend (full animation)

    // 0 = standing, 1 = fully bent.
    private float bendAmount;
    private float runFrameTimer;
    private int runIndex;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        standingSize = boxCollider.size;
        standingOffset = boxCollider.offset;

        LoadFrames();
        if (idleSprite != null) spriteRenderer.sprite = idleSprite;

        spriteRenderer.flipX = facingDirection < 0;
    }

    private void OnDisable()
    {
        // Stopped (army, ending, mini game): stand still instead of freezing mid-step.
        HorizontalInput = 0f;
        if (!IsBent && idleSprite != null && spriteRenderer != null) spriteRenderer.sprite = idleSprite;
        // Coroutines stop when the player is hidden (mini game): finish the bend pose right away.
        if (animRoutine == null) return;
        StopCoroutine(animRoutine);
        animRoutine = null;
        bendAmount = IsBent ? 1f : 0f;
        ApplyBendPose(IsBent);
        if (IsBent) IsBendComplete = true;
    }

    private void LoadFrames()
    {
        if (runFrames == null || runFrames.Length == 0) runFrames = LoadSorted("Player/Run");
        if (downFrames == null || downFrames.Length == 0) downFrames = LoadSorted("Player/Down");
        if (upFrames == null || upFrames.Length == 0) upFrames = LoadSorted("Player/Up");

        if (idleSprite == null)
        {
            if (downFrames.Length > 0) idleSprite = downFrames[0];
            else if (runFrames.Length > 0) idleSprite = runFrames[0];
        }
    }

    private static Sprite[] LoadSorted(string path)
    {
        return Resources.LoadAll<Sprite>(path).OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
    }

    private void Update()
    {
        float input = 0f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input -= 1f;

        HorizontalInput = input;

        float move = HorizontalInput * moveSpeed * Time.deltaTime;
        if (!Mathf.Approximately(move, 0f)) move = LimitByWalls(move);
        transform.position += Vector3.right * move;

        // Bent over an element: stay down until the player tries to move.
        if (IsBentForPickup && !Mathf.Approximately(input, 0f))
            StandUp();

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            TakeAction();
        }

        AnimateRun();
    }

    private readonly RaycastHit2D[] wallHits = new RaycastHit2D[8];
    private const float WallSkin = 0.02f;

    // The body is kinematic and moved by hand, so physics doesn't stop it:
    // cast the collider ahead and stop at solid (non-trigger) colliders, like the closed road.
    private float LimitByWalls(float move)
    {
        float dir = Mathf.Sign(move);
        var filter = new ContactFilter2D { useTriggers = false };
        int count = boxCollider.Cast(new Vector2(dir, 0f), filter, wallHits, Mathf.Abs(move) + WallSkin, true);
        float allowed = Mathf.Abs(move);
        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = wallHits[i];
            if (hit.collider == null || hit.collider.isTrigger) continue;
            if (hit.collider.attachedRigidbody != null && hit.collider.attachedRigidbody.gameObject == gameObject) continue;
            // Only walls in front (not the ground under the feet).
            if (hit.normal.x * dir > -0.5f) continue;
            allowed = Mathf.Min(allowed, Mathf.Max(0f, hit.distance - WallSkin));
        }
        return allowed * dir;
    }

    private void AnimateRun()
    {
        // While bending, bent or getting up, the bend animation owns the sprite.
        if (IsBent || animRoutine != null) return;

        if (Mathf.Approximately(HorizontalInput, 0f) || runFrames.Length == 0)
        {
            if (idleSprite != null) spriteRenderer.sprite = idleSprite;
            runFrameTimer = 0f;
            return;
        }

        // Moving right plays the run frames forward, moving left plays them backward.
        int step = HorizontalInput > 0f ? 1 : -1;
        runFrameTimer += Time.deltaTime * runFps;
        while (runFrameTimer >= 1f)
        {
            runFrameTimer -= 1f;
            runIndex = (runIndex + step + runFrames.Length) % runFrames.Length;
        }
        spriteRenderer.sprite = runFrames[runIndex];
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

    /// <summary>Bend down (used by Shelter). Stand up again with <see cref="Unbend"/>.</summary>
    public void Bend()
    {
        if (IsBent) return;
        StartBend(false);
    }

    /// <summary>Bend down to pick up an element. The player stands up as soon as they move.</summary>
    public void BendForPickup()
    {
        if (IsBent) return;
        StartBend(true);
    }

    public void Unbend()
    {
        if (!CanUnbend) return;
        StandUp();
    }

    /// <summary>Leaving a shelter: stand up even if the quick bend isn't finished.</summary>
    public void LeaveShelter()
    {
        if (IsBent && !IsBentForPickup) StandUp();
    }

    private void StartBend(bool forPickup)
    {
        IsBent = true;
        IsBendComplete = false;
        IsBentForPickup = forPickup;
        quickBend = !forPickup;

        if (animRoutine != null) StopCoroutine(animRoutine);
        animRoutine = StartCoroutine(PlayBendRoutine(true));
    }

    private void StandUp()
    {
        if (!IsBent) return;
        IsBent = false;
        IsBendComplete = false;
        IsBentForPickup = false;

        if (animRoutine != null) StopCoroutine(animRoutine);
        animRoutine = StartCoroutine(PlayBendRoutine(false));
    }

    private IEnumerator PlayBendRoutine(bool bendingDown)
    {
        Sprite[] frames = bendingDown ? downFrames : upFrames;
        // Shelter bends are quick (the player keeps walking back); the pickup bend plays the full animation.
        float fullDuration = frames.Length > 0 && !quickBend ? frames.Length / Mathf.Max(bendFps, 0.01f) : bendDuration;
        float speed = 1f / Mathf.Max(fullDuration, 0.01f);
        float target = bendingDown ? 1f : 0f;

        while (true)
        {
            // Continues from the current pose, so an interrupted bend gets up smoothly.
            bendAmount = Mathf.MoveTowards(bendAmount, target, speed * Time.deltaTime);
            ApplyBendPose(bendingDown);
            if (Mathf.Approximately(bendAmount, target)) break;
            yield return null;
        }

        if (bendingDown)
            IsBendComplete = true;

        animRoutine = null;
    }

    /// <summary>
    /// World height between the bent top and the standing top of the collider: a missile flying here
    /// hits a standing player and passes over a bent one.
    /// </summary>
    public float HeadHeightY
    {
        get
        {
            float scaleY = Mathf.Abs(transform.lossyScale.y);
            float bottom = transform.position.y + (standingOffset.y - standingSize.y * 0.5f) * scaleY;
            float standingHeight = standingSize.y * scaleY;
            return bottom + standingHeight * (1f + bentHeightRatio) * 0.5f;
        }
    }

    private void ApplyBendPose(bool bendingDown)
    {
        boxCollider.size = new Vector2(standingSize.x, Mathf.Lerp(standingSize.y, standingSize.y * bentHeightRatio, bendAmount));
        AnchorColliderBottom();

        Sprite[] frames = bendingDown ? downFrames : upFrames;
        if (frames.Length == 0) return;
        // Down frames go standing -> bent, up frames go bent -> standing.
        float progress = bendingDown ? bendAmount : 1f - bendAmount;
        int index = Mathf.Clamp(Mathf.FloorToInt(progress * frames.Length), 0, frames.Length - 1);
        spriteRenderer.sprite = frames[index];
    }

    private void AnchorColliderBottom()
    {
        // Keep the bottom of the collider on the ground; only the top moves.
        float standingBottom = standingOffset.y - (standingSize.y * 0.5f);
        float newCenterY = standingBottom + (boxCollider.size.y * 0.5f);
        boxCollider.offset = new Vector2(standingOffset.x, newCenterY);
    }
}
