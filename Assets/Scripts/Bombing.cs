using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bombing : MonoBehaviour
{
    public bool stopBombing;
    public static Bombing Instance;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        StartCoroutine(RunAtRandomIntervals());
    }

    IEnumerator RunAtRandomIntervals()
    {
        while (true)
        {
            float waitTime = Random.Range(8f, 12f);
            yield return new WaitForSeconds(waitTime);
            if(!stopBombing)
            Bomb();
            else continue;
        }
    }
    public void Bomb()
    {
        Debug.Log("bomb");
    }
}
