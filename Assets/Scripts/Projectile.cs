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

    private Sprite explosionSprite;
    private float explosionSize;
    private bool finished;

    public void LaunchMissile(Vector3 from, Vector3 dir, float missileSpeed, Collider2D hitTarget,
        Sprite explosion, float explosionScale)
    {
        kind = Kind.Missile;
        transform.position = from;
        direction = dir.normalized;
        speed = missileSpeed;
        Setup(hitTarget, explosion, explosionScale);
        FaceDirection(direction);
    }

    public void LaunchShell(Vector3 from, Vector3 to, float flightTime, float arc, Collider2D hitTarget,
        Sprite explosion, float explosionScale)
    {
        kind = Kind.Shell;
        start = from;
        end = to;
        duration = Mathf.Max(0.1f, flightTime);
        arcHeight = arc;
        transform.position = from;
        Setup(hitTarget, explosion, explosionScale);
    }

    private void Setup(Collider2D hitTarget, Sprite explosion, float explosionScale)
    {
        target = hitTarget;
        explosionSprite = explosion;
        explosionSize = explosionScale;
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
        // Artwork is expected to point to the right (+X).
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Explode()
    {
        finished = true;
        Explosion.Spawn(transform.position, explosionSprite, explosionSize,
            spriteRenderer != null ? spriteRenderer.sortingOrder + 1 : 50);
        Destroy(gameObject);
    }
}
