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