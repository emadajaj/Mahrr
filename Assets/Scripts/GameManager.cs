using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public NeighborhoodFateType neighborhoodFate;
    [SerializeField] private SpawnElements spawnElements;
    [SerializeField] private Transform startPos;
    [SerializeField] private Transform endPos;
    [SerializeField] private float wholeTimeSpan;
    [SerializeField] private float startTime;
    [Tooltip("Her house at the end of the road. Made automatically at the end if empty.")]
    [SerializeField] private GameObject girlHouse;
    [SerializeField] private Sprite IntactHouse;
    [SerializeField] private Sprite EmptyHouse;
    [SerializeField] private Sprite DamagedHouse;
    public float playerProgress;
    public float timeProgress;
    private float startX;
    private float endX;
    private float runningTime = 0;
    private bool timeStarted;

    public float MilitaryTimeScaleFactor;
    [Tooltip("Outside the country the player starts this far before the first element.")]
    [SerializeField] private float outsideStartBeforeFirstElement = 5f;

    public static GameManager Instance;
    /// <summary>The clock is running (started and not stopped by an ending or the military).</summary>
    public bool TimeRunning => timeStarted && MilitaryTimeScaleFactor > 0f;

    private void Awake()
    {
        Instance = this;
        MilitaryTimeScaleFactor = 1;
    }


    private void Start()
    {
        // "Girl House" is in the scene (visible in the editor at the end of the road); made here only if missing.
        if (girlHouse == null) girlHouse = MakeGirlHouse();
        PlaceGirlHouse();
        startX = startPos.position.x;
        endX = endPos.position.x;
        startTime += Time.time;
        SetNeighborhoodFate();
        if (neighborhoodFate == NeighborhoodFateType.Dicplaced)
        {
            spawnElements.SpawnNieghbor();
            // Her house keeps the girl house picture at the end of the road (the ending tells what happened).
        }
        if (neighborhoodFate == NeighborhoodFateType.Bombed)
        {
            spawnElements.SpawnHouseToParent();
        }

    }

    private void Update()
    {
        playerProgress = (Player.Instance.transform.position.x - startX) / (endX - startX);
        LogHouseNearTheEnd();

        // Checked here instead of a coroutine, which would die if the world is hidden for a mini game.
        if (!timeStarted && Time.time >= startTime) timeStarted = true;
        if (!timeStarted) return;
        runningTime += Time.deltaTime * MilitaryTimeScaleFactor;
        timeProgress = (runningTime) / wholeTimeSpan;
        

    }

    private void SetNeighborhoodFate()
    {
        int enumLength = System.Enum.GetValues(typeof(NeighborhoodFateType)).Length;
        int i = Random.Range(0, enumLength);
        neighborhoodFate = (NeighborhoodFateType)i;


    }

    private IEnumerator waitToStartTime()
    {
        yield return new WaitForSeconds(startTime);
        timeStarted = true;
    }
    public void changeHerHouseToDamage()
    {
        // Kept as the girl house picture, so the player always recognizes her house at the end.
    }
    public void changeHerHouseToIntact()
    {
        if (girlHouse != null && IntactHouse != null) girlHouse.GetComponent<SpriteRenderer>().sprite = IntactHouse;
    }

    /// <summary>Her house (girl house picture), standing on the sidewalk exactly at the end of the road (progress 1), with the end trigger.</summary>
    private GameObject MakeGirlHouse()
    {
        var house = new GameObject("Girl House");
        var sr = house.AddComponent<SpriteRenderer>();
        sr.sprite = IntactHouse;
        sr.sortingOrder = -20; // in front of every building
        float width = IntactHouse != null ? IntactHouse.bounds.size.x : 3f;
        float sidewalk = Player.Instance.GetComponent<Collider2D>().bounds.min.y + houseBottomAboveFeet;
        house.transform.position = new Vector3(endPos.position.x, sidewalk, 0f); // centered on the end

        // Arriving at the door ends the game.
        var trigger = house.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(1f, 4f);
        trigger.offset = new Vector2(0f, 2f); // reaching the end (its door) ends the game
        house.AddComponent<EndTrigger>();
        return house;
    }

    private bool houseLogged;
    // Tells in the Console what her house is doing when the player gets near it (to find why it isn't seen).
    private void LogHouseNearTheEnd()
    {
        if (houseLogged || playerProgress < 0.9f) return;
        houseLogged = true;
        if (girlHouse == null) { Debug.LogWarning("[GameManager] Her house is missing!"); return; }
        var sr = girlHouse.GetComponent<SpriteRenderer>();
        Debug.Log($"[GameManager] Her house: active={girlHouse.activeInHierarchy}, renderer={(sr != null && sr.enabled)}, " +
                  $"sprite={(sr != null && sr.sprite != null ? sr.sprite.name : "NONE")}, position={girlHouse.transform.position}, " +
                  $"bounds={(sr != null ? sr.bounds.ToString() : "-")}, order={(sr != null ? sr.sortingOrder : 0)}, player x={Player.Instance.transform.position.x:0.0}");
    }

    /// <summary>Her house: girl house picture, centered on the end of the road, standing on the sidewalk.</summary>
    private void PlaceGirlHouse()
    {
        girlHouse.SetActive(true);
        var sr = girlHouse.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            if (IntactHouse != null) sr.sprite = IntactHouse;
            sr.enabled = true;
            sr.color = Color.white;
        }
        float sidewalk = Player.Instance.GetComponent<Collider2D>().bounds.min.y + houseBottomAboveFeet;
        girlHouse.transform.position = new Vector3(endPos.position.x, sidewalk, 0f);
        Debug.Log($"[GameManager] Her house at x={endPos.position.x:0.0} (end of the road), y={sidewalk:0.00}");
    }

    [Tooltip("Her house's bottom, above the player's feet (the sidewalk line).")]
    [SerializeField] private float houseBottomAboveFeet = 0.7204f; // street tile walk row 201 px / 279
    public float HouseWidth => IntactHouse != null ? IntactHouse.bounds.size.x : 0f;
    public SpriteRenderer GirlHouseRenderer => girlHouse != null ? girlHouse.GetComponent<SpriteRenderer>() : null;
    /// <summary>
    /// After the smuggler's boat: same road, but outside the country. Keeps the date, money and
    /// call count; removes the first world's elements and events, stops the bombing, swaps the road
    /// to snow, puts the player back at the start and makes the dowry 10 gold.
    /// </summary>
    public void GoOutside(float monthsAtSea)
    {
        PlayerStats.Instance.IsOutside = true;
        if (girlHouse != null) girlHouse.SetActive(false); // outside, the end is the Skype call
        MilitaryTimeScaleFactor = 1;

        // No bombing outside.
        Bombing.Instance.stopBombing = true;
        Bombing.Instance.enabled = false;
        foreach (var p in FindObjectsByType<Projectile>(FindObjectsSortMode.None)) Destroy(p.gameObject);
        foreach (var e in FindObjectsByType<Explosion>(FindObjectsSortMode.None)) Destroy(e.gameObject);

        // Remove the first world's road.
        foreach (var e in FindObjectsByType<Element>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Destroy(e.gameObject); // its text is a child
        foreach (var e in FindObjectsByType<PassEvent>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Destroy(e.gameObject);
        foreach (var s in FindObjectsByType<Shelter>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Destroy(s.gameObject);

        // The crossing takes time.
        MonthYearTracker.Instance.AddMonths(monthsAtSea);

        Player.Instance.UseOutsideDowry();
        float firstElementX = spawnElements.SpawnOutsideWorld();

        // Start a little before the first element instead of walking the empty start of the road.
        float startX = startPos.position.x;
        if (firstElementX < float.MaxValue)
            startX = Mathf.Max(startX, firstElementX - outsideStartBeforeFirstElement);
        Transform player = Player.Instance.transform;
        player.position = new Vector3(startX, player.position.y, player.position.z);
        var body = player.GetComponent<Rigidbody2D>();
        if (body != null) body.position = player.position;
        var cameraFollow = FindFirstObjectByType<CameraFollow>();
        if (cameraFollow != null) cameraFollow.SnapToTarget();
    }

    public void EndGame()
    {
        MilitaryTimeScaleFactor = 0;
        Player.Instance.GetComponent<PlayerMovements>().enabled = false;
        Bombing.Instance.enabled = false;

    }
    
}
public enum NeighborhoodFateType
{
    Dicplaced, Bombed, Peace
}