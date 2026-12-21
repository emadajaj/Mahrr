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

    private void Awake()
    {
        Instance = this;
        MilitaryTimeScaleFactor = 1;
    }


    private void Start()
    {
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
        girlHouse.GetComponent<SpriteRenderer>().sprite = DamagedHouse;
    }
    public void changeHerHouseToIntact()
    {
        girlHouse.GetComponent<SpriteRenderer>().sprite = IntactHouse;
    }
    /// <summary>
    /// After the smuggler's boat: same road, but outside the country. Keeps the date, money and
    /// call count; removes the first world's elements and events, stops the bombing, swaps the road
    /// to snow, puts the player back at the start and makes the dowry 10 gold.
    /// </summary>
    public void GoOutside(float monthsAtSea)
    {
        PlayerStats.Instance.IsOutside = true;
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