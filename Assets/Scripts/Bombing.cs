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

    // Pictures from Drive (المقذوفات, انيميشن البيئة/Rocket explosion), shown at their own size.
    // Empty fields load Resources/Bombing/missile, mortar and Explosion/*.
    [Header("Missile (flies horizontally from the right)")]
    [Tooltip("Artwork points to the left (its flying direction).")]
    [SerializeField] private Sprite missileSprite;
    [SerializeField] private float missileSpeed = 10f;
    [Tooltip("How far beyond the right edge of the screen the missile starts.")]
    [SerializeField] private float missileSpawnMargin = 2f;

    [Header("Shell (falls straight down onto where the player will be)")]
    [Tooltip("Mortar shell; artwork points down.")]
    [SerializeField] private Sprite shellSprite;
    [Tooltip("Seconds from the top of the screen to the ground. Short enough to land on screen with the closer camera.")]
    [SerializeField] private float shellFlightTime = 0.9f;
    [Tooltip("Height above the top of the screen the shell starts.")]
    [SerializeField] private float shellSpawnMargin = 2f;

    [Header("Explosion")]
    [SerializeField] private Sprite[] explosionFrames;
    [SerializeField] private float explosionFps = 30f;
    [SerializeField] private int sortingOrder = 50;

    private void Awake()
    {
        Instance = this;
        if (missileSprite == null) missileSprite = Resources.Load<Sprite>("Bombing/missile");
        if (shellSprite == null) shellSprite = Resources.Load<Sprite>("Bombing/mortar");
        if (explosionFrames == null || explosionFrames.Length == 0)
        {
            explosionFrames = Resources.LoadAll<Sprite>("Bombing/Explosion");
            System.Array.Sort(explosionFrames, (a, b) => string.CompareOrdinal(a.name, b.name));
        }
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

        Projectile p = CreateProjectile("Missile", missileSprite);
        p.LaunchMissile(from, Vector3.left, Vector3.left, missileSpeed, target, explosionFrames, explosionFps);
    }

    private void FireShell()
    {
        Collider2D target = PlayerCollider();
        Transform player = Player.Instance.transform;
        Bounds b = target != null ? target.bounds : new Bounds(player.position, Vector3.one);

        // Aim where the player will be if they keep walking forward at their walking speed,
        // even if they are standing still right now: stopping (or stepping back) dodges it.
        float walkSpeed = 5f;
        if (player.TryGetComponent(out PlayerMovements movement)) walkSpeed = movement.MoveSpeed;
        float predictedX = b.center.x + walkSpeed * shellFlightTime;

        // Land at the player's feet, so it passes through their body on the way down.
        var to = new Vector3(predictedX, b.min.y, 0f);
        var from = new Vector3(predictedX, CameraTopEdge(b.center.y) + shellSpawnMargin, 0f); // straight above

        Projectile p = CreateProjectile("Shell", shellSprite);
        p.LaunchShell(from, to, Vector3.down, shellFlightTime, 0f, target, explosionFrames, explosionFps);
    }

    private Projectile CreateProjectile(string name, Sprite sprite)
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        sr.sprite = sprite; // own size, not scaled
        if (sprite == null) Debug.LogWarning("Bombing: missing sprite for " + name + " (Resources/Bombing)");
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
