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

    public static SpawnElements Instance;

    private void Awake()
    {
        Instance = this;
    }

    private float wholeDistance;
    private void Start()
    {
        wholeDistance = endPos.position.x - startPos.position.x;
        foreach (SpawnData spawnData in ElementsToSpawn)
        {
            // float range: Random.Range(0, 1) with ints is always 0, so probability was ignored.
            var x = Random.Range(0f, 1f);
            if (x > spawnData.probability) continue;
            var element = Instantiate(spawnData.element);
            element.transform.position = new Vector2(spawnData.distance * wholeDistance + startPos.position.x, -3);
            element.Spawn(spawnData.distance);
        }
        for (int i = 0; i < 3; i ++ )
        {
            int j = Random.Range(0, varialblePlaces.Count);
            float place = varialblePlaces[j];
            var element = variableElements[i];
            varialblePlaces.Remove(place);
            var spawnedElement = Instantiate(element);
            spawnedElement.transform.position = new Vector2(place * wholeDistance + startPos.position.x, -3);
            spawnedElement.Spawn(place);
        }

        foreach (SpawnEventData eventData in EventsToSpawn)
        {
            var passEvent = Instantiate(eventData.passEvent);
            passEvent.transform.position = new Vector2(eventData.distance * wholeDistance + startPos.position.x, -3);
            //passEvent.Spawn();
        }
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
