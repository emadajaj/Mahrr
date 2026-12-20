using TMPro;
using UnityEngine;

public class ElementText : MonoBehaviour
{
    [SerializeField] private Color textOriginalColor;
    [SerializeField] private Color textHighlighgtColor;
    [SerializeField] private TMP_Text text;

    public void SetText(string textToDispaly)
    {
        text.text = textToDispaly;
    }
    public void PlayerIsOverElement()
    {
        text.color = textHighlighgtColor;
    }
    public void PlayerPassElement()
    {
        text.color = textOriginalColor;
    }
}
