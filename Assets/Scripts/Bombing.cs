using System.Collections;
using UnityEngine;

public class Bombing : MonoBehaviour
{
    public bool stopBombing;
    public static Bombing Instance;

    [Header("Timing")]
    [SerializeField] private float minInterval = 8f;
    [SerializeField] private float maxInterval = 12f;
    [Tooltip("Chance that an attack is a missile; otherwise it is a shell.")]
    [Range(0f, 1f)] [SerializeField] private float missileChance = 0.5f;

    [Header("Missile (flies horizontally from the right)")]
    [Tooltip("Leave empty for a placeholder. Artwork should point to the right.")]
    [SerializeField] private Sprite missileSprite;
    [SerializeField] private Vector2 missileSize = new Vector2(1.2f, 0.35f);
    [SerializeField] private float missileSpeed = 10f;
    [Tooltip("How far beyond the right edge of the screen the missile starts.")]
    [SerializeField] private float missileSpawnMargin = 2f;

    [Header("Shell (falls onto where the player will be)")]
    [Tooltip("Leave empty for a placeholder. Artwork should point to the right.")]
    [SerializeField] private Sprite shellSprite;
    [SerializeField] private Vector2 shellSize = new Vector2(0.6f, 0.3f);
    [SerializeField] private float shellFlightTime = 1.8f;
    [Tooltip("Horizontal distance (to the right) the shell is fired from.")]
    [SerializeField] private float shellStartOffsetX = 6f;
    [Tooltip("Height above the top of the screen the shell starts.")]
    [SerializeField] private float shellSpawnMargin = 2f;
    [SerializeField] private float shellArcHeight = 2f;

    [Header("Explosion")]
    [Tooltip("Leave empty for a placeholder.")]
    [SerializeField] private Sprite explosionSprite;
    [SerializeField] private float explosionSize = 1.5f;
    [SerializeField] private int sortingOrder = 50;

    private void Awake()
    {
        Instance = this;
    }

    // OnEnable (not Start) so bombing resumes after the world was hidden for a mini game.
    private void OnEnable()
    {
        StartCoroutine(RunAtRandomIntervals());
    }

    IEnumerator RunAtRandomIntervals()
    {
        while (true)
        {
            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);
            if (!stopBombing && enabled)
                Bomb();
        }
    }

    public void Bomb()
    {
        if (Player.Instance == null || Player.Instance.IsDead) return;

        if (Random.value < missileChance)
            FireMissile();
        else
            FireShell();
    }

    private void FireMissile()
    {
        Collider2D target = PlayerCollider();
        Vector3 playerCenter = target != null ? target.bounds.center : Player.Instance.transform.position;

        float spawnX = CameraRightEdge(playerCenter.x) + missileSpawnMargin;
        // Head height: bending down under it saves the player, standing gets hit.
        float y = playerCenter.y;
        if (Player.Instance.TryGetComponent(out PlayerMovements movement)) y = movement.HeadHeightY;
        var from = new Vector3(spawnX, y, 0f);

        Projectile p = CreateProjectile("Missile", missileSprite, missileSize, new Color(0.25f, 0.25f, 0.25f));
        p.LaunchMissile(from, Vector3.left, missileSpeed, target, explosionSprite, explosionSize);
    }

    private void FireShell()
    {
        Collider2D target = PlayerCollider();
        Transform player = Player.Instance.transform;
        Bounds b = target != null ? target.bounds : new Bounds(player.position, Vector3.one);

        // Aim where the player will be if they keep moving at the same speed.
        float velocityX = 0f;
        if (player.TryGetComponent(out PlayerMovements movement) && movement.enabled)
            velocityX = movement.VelocityX;
        float predictedX = b.center.x + velocityX * shellFlightTime;

        // Land at the player's feet, so it passes through their body on the way down.
        var to = new Vector3(predictedX, b.min.y, 0f);
        var from = new Vector3(predictedX + shellStartOffsetX, CameraTopEdge(b.center.y) + shellSpawnMargin, 0f);

        Projectile p = CreateProjectile("Shell", shellSprite, shellSize, new Color(0.35f, 0.3f, 0.2f));
        p.LaunchShell(from, to, shellFlightTime, shellArcHeight, target, explosionSprite, explosionSize);
    }

    private Projectile CreateProjectile(string name, Sprite sprite, Vector2 size, Color placeholderColor)
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        if (sprite != null)
        {
            sr.sprite = sprite;
            Vector2 native = sprite.bounds.size;
            go.transform.localScale = new Vector3(size.x / native.x, size.y / native.y, 1f);
        }
        else
        {
            sr.sprite = RuntimeSprites.Square; // 1x1 unit
            sr.color = placeholderColor;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
        }
        return go.AddComponent<Projectile>();
    }

    private static Collider2D PlayerCollider()
    {
        return Player.Instance.GetComponent<Collider2D>();
    }

    private static float CameraRightEdge(float fallbackX)
    {
        Camera cam = Camera.main;
        if (cam == null) return fallbackX + 10f;
        return cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, -cam.transform.position.z)).x;
    }

    private static float CameraTopEdge(float fallbackY)
    {
        Camera cam = Camera.main;
        if (cam == null) return fallbackY + 6f;
        return cam.ViewportToWorldPoint(new Vector3(0.5f, 1f, -cam.transform.position.z)).y;
    }
}
