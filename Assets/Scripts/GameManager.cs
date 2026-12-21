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
    [Tooltip("Real seconds of walking before her house when the buildings go away and her house appears.")]
    [SerializeField] private float revealHouseSeconds = 5f;
    private bool houseRevealed;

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
        if (girlHouse == null) girlHouse = MakeGirlHouse();
        girlHouse.SetActive(false); // appears near the end (RevealGirlHouse)
        startX = startPos.position.x;
        endX = endPos.position.x;
        startTime += Time.time;
        SetNeighborhoodFate();
        if (neighborhoodFate == NeighborhoodFateType.Dicplaced)
        {
            spawnElements.SpawnNieghbor();
            girlHouse.GetComponent<SpriteRenderer>().sprite = EmptyHouse;
        }
        if (neighborhoodFate == NeighborhoodFateType.Bombed)
        {
            spawnElements.SpawnHouseToParent();
        }

    }

    private void Update()
    {
        playerProgress = (Player.Instance.transform.position.x - startX) / (endX - startX);
        CheckRevealGirlHouse();
        // Checked here instead of a coroutine, which would die if the world is hidden for a mini game.
        if (!timeStarted && Time.time >= startTime) timeStarted = true;
        if (!timeStarted) return;
        runningTime += Time.deltaTime * MilitaryTimeScaleFactor;
        timeProgress = (runningTime) / wholeTimeSpan;
        

    }

    // About 5 real seconds of walking before the end: all the buildings go and her house
    // (the girl house picture) stands alone at the very end of the road, where the player reaches it.
    private void CheckRevealGirlHouse()
    {
        if (houseRevealed || girlHouse == null || PlayerStats.Instance == null || PlayerStats.Instance.IsOutside) return;
        float speed = 5f;
        if (Player.Instance.TryGetComponent(out PlayerMovements movement)) speed = movement.MoveSpeed;
        if (endX - Player.Instance.transform.position.x > speed * revealHouseSeconds) return;
        houseRevealed = true;
        if (RoadDecor.Instance != null) RoadDecor.Instance.RemoveBuildings();
        girlHouse.SetActive(true);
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
        if (girlHouse != null && DamagedHouse != null) girlHouse.GetComponent<SpriteRenderer>().sprite = DamagedHouse;
    }
    public void changeHerHouseToIntact()
    {
        if (girlHouse != null && IntactHouse != null) girlHouse.GetComponent<SpriteRenderer>().sprite = IntactHouse;
    }

    /// <summary>Her house, standing on the sidewalk right after the end of the road, with the end trigger.</summary>
    private GameObject MakeGirlHouse()
    {
        var house = new GameObject("Girl House");
        var sr = house.AddComponent<SpriteRenderer>();
        sr.sprite = IntactHouse;
        sr.sortingOrder = -25;
        float width = IntactHouse != null ? IntactHouse.bounds.size.x : 3f;
        float sidewalk = Player.Instance.GetComponent<Collider2D>().bounds.min.y + houseBottomAboveFeet;
        house.transform.position = new Vector3(endPos.position.x + width * 0.5f, sidewalk, 0f);

        // Arriving at the door ends the game.
        var trigger = house.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(1f, 4f);
        trigger.offset = new Vector2(-width * 0.5f + 0.5f, 2f);
        house.AddComponent<EndTrigger>();
        return house;
    }

    [Tooltip("Her house's bottom, above the player's feet (the sidewalk line).")]
    [SerializeField] private float houseBottomAboveFeet = 0.59f;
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