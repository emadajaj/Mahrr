using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextManager : MonoBehaviour
{
    public ElementText ElementTextPrefab;
    [SerializeField] private TMP_Text mainText;
    public static TextManager Instace;
    private Coroutine waitRoutine;

    private void Awake()
    {
        Instace = this;
    }

    public void DisplayText(string messege)
    {
        mainText.text = messege;
        if(waitRoutine!= null)
        {
            StopCoroutine(waitRoutine);
        }
        waitRoutine = StartCoroutine(waitAndTurnOffText());
    }

    // Hidden for a mini game: the timer coroutine stops, so hide the text instead of leaving it stuck.
    private void OnDisable()
    {
        if (mainText != null) mainText.gameObject.SetActive(false);
        waitRoutine = null;
    }

    IEnumerator waitAndTurnOffText()
    {
        mainText.gameObject.SetActive(true);
        yield return new WaitForSeconds(5);
        mainText.gameObject.SetActive(false);
    }
}
