using System.Collections.Generic;
using Unity.Android.Gradle;
using UnityEngine;

public class SpawnElements : MonoBehaviour
{
    [SerializeField] private List<SpawnData> ElementsToSpawn;
    [SerializeField] private List<float> varialblePlaces;
    [SerializeField] private List<Element> variableElements;
    [SerializeField] private GameObject road;
    [SerializeField] private Transform startPos;
    [SerializeField] private Transform endPos;
    [SerializeField] private List<SpawnEventData> EventsToSpawn;
    [SerializeField] private SpawnData HerNeighbor;
    [SerializeField] private SpawnData agriculturalRoad;
    [SerializeField] private SpawnData MoneyFromBrother;
    [SerializeField] private SpawnData HouseToHerParent;

    [Header("Outside the country (after the smuggler)")]
    [SerializeField] private List<SpawnData> outsideElementsToSpawn;
    [SerializeField] private List<float> outsideVariablePlaces;
    [SerializeField] private List<Element> outsideVariableElements;
    [SerializeField] private List<SpawnEventData> outsideEventsToSpawn;
    [Tooltip("Road tile outside (snow). Tiled along the same length as the road.")]
    [SerializeField] private Sprite outsideRoadSprite;

    public static SpawnElements Instance;

    private void Awake()
    {
        Instance = this;
    }

    private float wholeDistance;
    private void Start()
    {
        wholeDistance = endPos.position.x - startPos.position.x;
        SpawnWorld(ElementsToSpawn, varialblePlaces, variableElements, EventsToSpawn);
    }

    /// <summary>Spawns the outside-the-country elements and swaps the road to snow.
    /// Returns the x of the first element on the road, so the player can start near it.</summary>
    public float SpawnOutsideWorld()
    {
        earliestSpawnX = float.MaxValue;
        wholeDistance = endPos.position.x - startPos.position.x;
        if (outsideRoadSprite != null) SetRoadSprite(outsideRoadSprite);
        SpawnWorld(outsideElementsToSpawn, outsideVariablePlaces, outsideVariableElements, outsideEventsToSpawn);

        // The safe house for her family is still on the road outside, if her area gets bombed and it isn't bought yet.
        if (GameManager.Instance.neighborhoodFate == NeighborhoodFateType.Bombed && !PlayerStats.Instance.BoughtAHouseToHerFamily)
            SpawnHouseToParent();

        return earliestSpawnX;
    }

    private float earliestSpawnX = float.MaxValue;
    private void NoteSpawn(float x)
    {
        if (x < earliestSpawnX) earliestSpawnX = x;
    }

    private void SpawnWorld(List<SpawnData> fixedElements, List<float> places, List<Element> variables, List<SpawnEventData> events)
    {
        if (fixedElements != null)
        {
            foreach (SpawnData spawnData in fixedElements)
            {
                // float range: Random.Range(0, 1) with ints is always 0, so probability was ignored.
                var x = Random.Range(0f, 1f);
                if (x > spawnData.probability) continue;
                var element = Instantiate(spawnData.element);
                element.transform.position = new Vector2(spawnData.distance * wholeDistance + startPos.position.x, -3);
                element.Spawn(spawnData.distance);
                NoteSpawn(element.transform.position.x);
            }
        }

        // Each variable element goes to a random free place.
        if (places != null && variables != null)
        {
            var freePlaces = new List<float>(places);
            foreach (Element element in variables)
            {
                if (freePlaces.Count == 0 || element == null) break;
                int j = Random.Range(0, freePlaces.Count);
                float place = freePlaces[j];
                freePlaces.RemoveAt(j);
                var spawnedElement = Instantiate(element);
                spawnedElement.transform.position = new Vector2(place * wholeDistance + startPos.position.x, -3);
                spawnedElement.Spawn(place);
                NoteSpawn(spawnedElement.transform.position.x);
            }
        }

        if (events != null)
        {
            foreach (SpawnEventData eventData in events)
            {
                var passEvent = Instantiate(eventData.passEvent);
                passEvent.transform.position = new Vector2(eventData.distance * wholeDistance + startPos.position.x, -3);
                NoteSpawn(passEvent.transform.position.x);
            }
        }
    }

    private GameObject outsideRoad;

    // The road GameObject keeps its scale (Start/End are its children); a tiled copy draws the new tile.
    private void SetRoadSprite(Sprite sprite)
    {
        var roadRenderer = road.GetComponent<SpriteRenderer>();
        Bounds b = roadRenderer.bounds;
        roadRenderer.enabled = false;

        if (outsideRoad == null)
        {
            outsideRoad = new GameObject("Road (Outside)");
            var sr = outsideRoad.AddComponent<SpriteRenderer>();
            sr.sortingLayerID = roadRenderer.sortingLayerID;
            sr.sortingOrder = roadRenderer.sortingOrder;
        }
        outsideRoad.transform.position = b.center;
        var tiled = outsideRoad.GetComponent<SpriteRenderer>();
        tiled.sprite = sprite;
        tiled.drawMode = SpriteDrawMode.Tiled;
        tiled.tileMode = SpriteTileMode.Continuous;
        tiled.size = new Vector2(b.size.x, b.size.y);
    }
    public void SpawnNieghbor()
    {
        SpawnData(HerNeighbor);
    }
    public void SpawnAgriculturalRoad()
    {
        SpawnData(agriculturalRoad);
    }
    public void SpawnHouseToParent()
    {
        SpawnData(HouseToHerParent);
    }

    public void SpawnMoneyFromBrother()
    {
        SpawnData(MoneyFromBrother);
    }
    private void SpawnData(SpawnData spawnData)
    {
        float x = Random.Range(0f, 1f);
        if (x > spawnData.probability) return;
        var element = Instantiate(spawnData.element);
        element.transform.position = new Vector2(spawnData.distance * wholeDistance + startPos.position.x, -3);
        element.Spawn(spawnData.distance);
    }

    



}

[System.Serializable]
public class SpawnData
{
    public Element element;
    public float distance;
    public float probability = 1;
}
[System.Serializable]

public class SpawnEventData
{
    public PassEvent passEvent;
    public float distance;
}
