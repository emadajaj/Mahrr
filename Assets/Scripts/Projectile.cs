using UnityEngine;

/// <summary>
/// A missile (flies horizontally) or a shell (falls in an arc onto a predicted spot).
/// Spawned from code by <see cref="Bombing"/>. Hits are checked by bounds overlap
/// with the player's collider, so no physics layers or triggers need setting up.
/// </summary>
public class Projectile : MonoBehaviour
{
    public enum Kind { Missile, Shell }

    private Kind kind;
    private Collider2D target;
    private SpriteRenderer spriteRenderer;

    // Missile
    private Vector3 direction;
    private float speed;
    private float lifeTime;
    private const float MaxMissileLife = 12f;

    // Shell
    private Vector3 start;
    private Vector3 end;
    private float duration;
    private float arcHeight;
    private float elapsed;

    private Sprite[] explosionFrames;
    private float explosionFps;
    private Vector3 artForward = Vector3.right;
    private bool finished;

    public void LaunchMissile(Vector3 from, Vector3 dir, Vector3 artDirection, float missileSpeed, Collider2D hitTarget,
        Sprite[] explosion, float fps)
    {
        kind = Kind.Missile;
        artForward = artDirection;
        transform.position = from;
        direction = dir.normalized;
        speed = missileSpeed;
        Setup(hitTarget, explosion, fps);
        FaceDirection(direction);
    }

    public void LaunchShell(Vector3 from, Vector3 to, Vector3 artDirection, float flightTime, float arc, Collider2D hitTarget,
        Sprite[] explosion, float fps)
    {
        kind = Kind.Shell;
        artForward = artDirection;
        start = from;
        end = to;
        duration = Mathf.Max(0.1f, flightTime);
        arcHeight = arc;
        transform.position = from;
        Setup(hitTarget, explosion, fps);
    }

    private void Setup(Collider2D hitTarget, Sprite[] explosion, float fps)
    {
        target = hitTarget;
        explosionFrames = explosion;
        explosionFps = fps;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (finished) return;

        if (kind == Kind.Missile)
        {
            transform.position += direction * speed * Time.deltaTime;
            lifeTime += Time.deltaTime;
            if (lifeTime > MaxMissileLife)
            {
                Destroy(gameObject);
                return;
            }
        }
        else
        {
            Vector3 previous = transform.position;
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos.y += arcHeight * 4f * t * (1f - t);
            transform.position = pos;
            FaceDirection(pos - previous);

            if (t >= 1f)
            {
                // Reached the ground without touching the player.
                Explode();
                return;
            }
        }

        if (HitsTarget())
        {
            if (Player.Instance != null) Player.Instance.TakeDamage(1);
            Explode();
        }
    }

    private bool HitsTarget()
    {
        if (target == null || !target.enabled || spriteRenderer == null) return false;
        Bounds mine = spriteRenderer.bounds, theirs = target.bounds;
        if (kind == Kind.Missile)
        {
            // Only the missile's flight line counts, so it passes just over a bent player.
            float y = transform.position.y;
            return mine.max.x >= theirs.min.x && mine.min.x <= theirs.max.x
                && y >= theirs.min.y && y <= theirs.max.y;
        }
        return mine.Intersects(theirs);
    }

    private void FaceDirection(Vector3 dir)
    {
        if (dir.sqrMagnitude < 0.000001f) return;
        // Turn the artwork (pointing along artForward) toward the flight direction.
        float angle = (Mathf.Atan2(dir.y, dir.x) - Mathf.Atan2(artForward.y, artForward.x)) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Explode()
    {
        finished = true;
        Explosion.Spawn(transform.position, explosionFrames, explosionFps,
            spriteRenderer != null ? spriteRenderer.sortingOrder + 1 : 50);
        Destroy(gameObject);
    }
}
