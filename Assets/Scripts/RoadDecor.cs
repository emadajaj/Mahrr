using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the look of the road from the art in Resources/Decor:
///  - Tiles: "street tile" (inside), "snow tile" (outside), "electric pole" (inside, repeated so the wires connect).
///  - Buildings: side by side in random order. Names with "snow" are for outside, the rest for inside.
///    "university" is the first building the camera sees and appears once. ("girl house" is not used here.)
///  - Foreground: silhouettes in front of the road and the player, spaced out along the road.
///    Names with "war" (rubble, barriers) are only used inside.
/// Everything is made at runtime, so new pictures can just be dropped into those folders.
/// </summary>
public class RoadDecor : MonoBehaviour
{
    public static RoadDecor Instance;

    [Header("Road")]
    [SerializeField] private Transform roadStart;
    [SerializeField] private Transform roadEnd;
    [Tooltip("The old stretched road sprite, hidden when the decor is built.")]
    [SerializeField] private SpriteRenderer oldRoad;
    [Tooltip("How far the decor goes past the start and the end of the road.")]
    [SerializeField] private float extraLength = 30f;

    [Header("Rows inside each tile (pixels from the top of the picture)")]
    [Tooltip("Row of the street tile where the player's feet are: on the road, under the sidewalk.")]
    [SerializeField] private float streetWalkRow = 201f;
    [SerializeField] private float streetRoadBottomRow = 238f;
    [SerializeField] private float streetBuildingsRow = 0f;
    [SerializeField] private float streetPoleRow = 49f;
    [SerializeField] private float snowWalkRow = 219f;
    [SerializeField] private float snowRoadBottomRow = 263f;
    [SerializeField] private float snowBuildingsRow = 70f;

    [Header("Foreground")]
    [SerializeField] private float foregroundGapMin = 5f;
    [SerializeField] private float foregroundGapMax = 11f;
    [Tooltip("No foreground object closer than this to where the player starts.")]
    [SerializeField] private float foregroundClearAtStart = 3f;
    [SerializeField] private float foregroundSink = 0.05f;

    [Header("Sorting (player is 0, elements 2)")]
    [SerializeField] private int buildingsOrder = -30;
    [SerializeField] private int roadOrder = -10;
    [SerializeField] private int poleOrder = -5;
    [SerializeField] private int foregroundOrder = 30;

    private Transform root;
    private Transform buildingsRoot;
    [Tooltip("Inside the country no buildings are placed after this part of the road (her house is at 1).")]
    [SerializeField] private float buildingsUntilProgress = 0.94f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Build(false);
    }

    /// <summary>Builds (or rebuilds) the decor for inside the country or outside it.</summary>
    public void Build(bool outside)
    {
        if (root != null) Destroy(root.gameObject);
        root = new GameObject(outside ? "Road Decor (Outside)" : "Road Decor").transform;
        if (oldRoad != null) oldRoad.enabled = false;

        float xMin = roadStart.position.x - extraLength;
        float xMax = roadEnd.position.x + extraLength;
        float walkY = PlayerFeetY();

        Sprite tile = Load<Sprite>(outside ? "Decor/Tiles/snow tile" : "Decor/Tiles/street tile");
        if (tile == null) return;
        float ppu = tile.pixelsPerUnit;
        float tileTop = walkY + (outside ? snowWalkRow : streetWalkRow) / ppu;
        float tileHeight = tile.bounds.size.y;

        // Road tiles, repeated along the road.
        var road = Tiled("Road Tiles", tile, roadOrder);
        road.size = new Vector2(xMax - xMin, tileHeight);
        road.transform.position = new Vector3((xMin + xMax) * 0.5f, tileTop - tileHeight * 0.5f, 0f);

        // Electric poles, one after the other so the wires connect (inside only).
        if (!outside)
        {
            Sprite pole = Load<Sprite>("Decor/Tiles/electric pole");
            if (pole != null)
            {
                var poles = Tiled("Electric Poles", pole, poleOrder);
                float h = pole.bounds.size.y;
                poles.size = new Vector2(xMax - xMin, h);
                float bottom = tileTop - streetPoleRow / ppu;
                poles.transform.position = new Vector3((xMin + xMax) * 0.5f, bottom + h * 0.5f, 0f);
            }
        }

        float buildingsBottom = tileTop - (outside ? snowBuildingsRow : streetBuildingsRow) / ppu;
        BuildBuildings(outside, xMin, xMax, buildingsBottom);

        float foregroundBottom = tileTop - (outside ? snowRoadBottomRow : streetRoadBottomRow) / ppu - foregroundSink;
        BuildForeground(outside, xMin, xMax, foregroundBottom);
    }

    /// <summary>Near the end: takes all the buildings away so only her house stands there.</summary>
    public void RemoveBuildings()
    {
        if (buildingsRoot != null) buildingsRoot.gameObject.SetActive(false);
    }

    private void BuildBuildings(bool outside, float xMin, float xMax, float bottom)
    {
        buildingsRoot = new GameObject("Buildings").transform;
        buildingsRoot.SetParent(root, false);
        Sprite university = null;
        var pool = new List<Sprite>();
        foreach (Sprite s in Resources.LoadAll<Sprite>("Decor/Buildings"))
        {
            string n = s.name.ToLowerInvariant();
            if (n.Contains("girl")) continue;
            if (n.Contains("university")) { university = s; continue; }
            if (n.Contains("snow") == outside) pool.Add(s);
        }
        if (pool.Count == 0 && university == null) return;

        // Her house stands right after the end of the road (inside): leave its place free.
        // Inside: the buildings stop at 0.94 of the road, so her house at the end stands alone.
        float buildingsEnd = outside ? xMax
            : roadStart.position.x + buildingsUntilProgress * (roadEnd.position.x - roadStart.position.x);

        var bag = new ShuffleBag(pool);
        float startX = xMin;

        if (!outside && university != null)
        {
            // The university is the first thing on the left of the screen when the game starts.
            float cameraLeft = CameraLeftEdge();
            PlaceBuilding(university, cameraLeft, bottom);

            // Fill to the left of it too, in case the player walks back.
            float x = cameraLeft;
            while (x > xMin && pool.Count > 0)
            {
                Sprite s = bag.Next();
                x -= Width(s);
                PlaceBuilding(s, x, bottom);
            }
            startX = cameraLeft + Width(university);
        }

        float right = startX;
        while (right < buildingsEnd && pool.Count > 0)
        {
            Sprite s = bag.Next();
            if (!outside && right + Width(s) > buildingsEnd) break;
            PlaceBuilding(s, right, bottom);
            right += Width(s);
        }
    }

    private void PlaceBuilding(Sprite s, float leftX, float bottom)
    {
        // The pictures are used as they are in Drive (not cropped): line up their visible parts.
        var span = VisibleSpan(s);
        var sr = MakeSprite(s.name, s, buildingsOrder);
        sr.transform.SetParent(buildingsRoot, false);
        sr.transform.position = new Vector3(leftX - span.left, bottom, 0f);
    }

    private static readonly Dictionary<Sprite, (float left, float right)> spans = new Dictionary<Sprite, (float, float)>();

    private static float Width(Sprite s)
    {
        var span = VisibleSpan(s);
        return span.right - span.left;
    }

    // Left and right edges of the non-transparent pixels, in units from the pivot.
    // Needs Read/Write on the texture (set for Decor/Buildings); otherwise the whole picture is used.
    private static (float left, float right) VisibleSpan(Sprite s)
    {
        if (spans.TryGetValue(s, out var cached)) return cached;
        Rect rect = s.rect;
        int left = 0, right = (int)rect.width - 1;
        Texture2D tex = s.texture;
        if (tex != null && tex.isReadable)
        {
            Color32[] px = tex.GetPixels32();
            int w = tex.width, x0 = (int)rect.x, y0 = (int)rect.y;
            int minX = int.MaxValue, maxX = -1;
            for (int y = 0; y < (int)rect.height; y += 2)
            {
                int row = (y0 + y) * w + x0;
                for (int x = 0; x < (int)rect.width; x++)
                {
                    if (px[row + x].a <= 25) continue;
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                }
            }
            if (maxX >= 0) { left = minX; right = maxX; }
        }
        float ppu = s.pixelsPerUnit;
        var result = ((left - s.pivot.x) / ppu, (right + 1 - s.pivot.x) / ppu);
        spans[s] = result;
        return result;
    }

    private void BuildForeground(bool outside, float xMin, float xMax, float bottom)
    {
        var pool = new List<Sprite>();
        foreach (Sprite s in Resources.LoadAll<Sprite>("Decor/Foreground"))
        {
            if (outside && s.name.ToLowerInvariant().Contains("war")) continue;
            pool.Add(s);
        }
        if (pool.Count == 0) return;

        var bag = new ShuffleBag(pool);
        float playerX = Player.Instance != null ? Player.Instance.transform.position.x : xMin;
        float x = xMin + Random.Range(foregroundGapMin, foregroundGapMax);
        while (x < xMax)
        {
            Sprite s = bag.Next();
            float w = Width(s);
            if (Mathf.Abs(x + w * 0.5f - playerX) > foregroundClearAtStart + w * 0.5f)
            {
                var sr = MakeSprite(s.name, s, foregroundOrder);
                sr.flipX = Random.value < 0.5f;
                sr.transform.position = new Vector3(x + w * 0.5f, bottom, 0f);
            }
            x += w + Random.Range(foregroundGapMin, foregroundGapMax);
        }
    }

    private SpriteRenderer MakeSprite(string name, Sprite sprite, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return sr;
    }

    private SpriteRenderer Tiled(string name, Sprite sprite, int order)
    {
        var sr = MakeSprite(name, sprite, order);
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        return sr;
    }

    private static T Load<T>(string path) where T : Object
    {
        var asset = Resources.Load<T>(path);
        if (asset == null) Debug.LogWarning("RoadDecor: missing Resources/" + path);
        return asset;
    }

    private float PlayerFeetY()
    {
        if (Player.Instance != null && Player.Instance.TryGetComponent(out Collider2D c))
            return c.bounds.min.y;
        return -3.9f;
    }

    private float CameraLeftEdge()
    {
        Camera cam = Camera.main;
        if (cam == null) return roadStart.position.x;
        return cam.ViewportToWorldPoint(new Vector3(0f, 0.5f, -cam.transform.position.z)).x;
    }

    // Random order without the same picture twice in a row.
    private class ShuffleBag
    {
        private readonly List<Sprite> items;
        private readonly List<Sprite> bag = new List<Sprite>();
        private Sprite last;

        public ShuffleBag(List<Sprite> items) { this.items = items; }

        public Sprite Next()
        {
            if (bag.Count == 0)
            {
                bag.AddRange(items);
                for (int i = bag.Count - 1; i > 0; i--)
                {
                    int j = Random.Range(0, i + 1);
                    (bag[i], bag[j]) = (bag[j], bag[i]);
                }
                if (bag.Count > 1 && bag[bag.Count - 1] == last)
                    (bag[0], bag[bag.Count - 1]) = (bag[bag.Count - 1], bag[0]);
            }
            Sprite s = bag[bag.Count - 1];
            bag.RemoveAt(bag.Count - 1);
            last = s;
            return s;
        }
    }
}
