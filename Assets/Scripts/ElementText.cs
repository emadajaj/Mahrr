using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ElementText : MonoBehaviour
{
    [SerializeField]
    private Color textOriginalColor =
        new Color(0.36f, 0.78f, 0.22f);

    [SerializeField]
    private Color textHighlighgtColor =
        new Color(0.55f, 0.95f, 0.35f);

    [SerializeField] private TMP_Text text;

    private const float PixelsPerUnit = 279f;
    private const float Gap = 8f / PixelsPerUnit;

    private Transform canvasRoot;

    private void Awake()
    {
        BuildLook();
    }

    private void BuildLook()
    {
        if (text == null)
        {
            text = GetComponentInChildren<TMP_Text>(true);
        }

        if (text == null)
        {
            Debug.LogError("ElementText: TMP Text not found!", this);
            return;
        }

        var panelSprite = Resources.Load<Sprite>("UI/Rectangle 1 copy");
        var arrowSprite = Resources.Load<Sprite>("UI/Triangle 1 copy");

        if (panelSprite == null || arrowSprite == null)
        {
            Debug.LogError("ElementText: UI sprites not found in Resources/UI");
            return;
        }

        foreach (var graphic in GetComponentsInChildren<Graphic>(true))
        {
            if (graphic != text)
                graphic.enabled = false;
        }

        canvasRoot = text.canvas != null
            ? text.canvas.transform
            : text.rectTransform.parent;

        if (canvasRoot == null)
        {
            Debug.LogError("ElementText: Canvas root not found!", this);
            return;
        }

        Vector2 arrowSize = arrowSprite.rect.size / PixelsPerUnit;
        Vector2 panelSize = panelSprite.rect.size / PixelsPerUnit;

        var arrow = NewImage("Arrow", arrowSprite, arrowSize);
        arrow.anchoredPosition =
            new Vector2(0f, arrowSize.y * 0.5f);

        var panel = NewImage("Panel", panelSprite, panelSize);
        panel.anchoredPosition =
            new Vector2(0f, arrowSize.y + Gap + panelSize.y * 0.5f);

        var rt = text.rectTransform;

        rt.SetParent(panel, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);

        rt.offsetMin = new Vector2(12f, 8f) / PixelsPerUnit;
        rt.offsetMax = -new Vector2(12f, 8f) / PixelsPerUnit;

        rt.localScale = Vector3.one;

        text.enableAutoSizing = true;
        text.fontSizeMin = 0.06f;
        text.fontSizeMax = 54f / PixelsPerUnit;

        text.alignment = TextAlignmentOptions.Center;
        text.color = textOriginalColor;
        text.fontStyle = FontStyles.Bold;

        // Outline completely removed.
    }

    private RectTransform NewImage(
        string objectName,
        Sprite sprite,
        Vector2 size)
    {
        var go = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image)
        );

        var rt = (RectTransform)go.transform;

        rt.SetParent(canvasRoot, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;

        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;

        return rt;
    }

    public void SetText(string textToDisplay)
    {
        if (text == null)
            return;

        if (string.IsNullOrEmpty(textToDisplay))
        {
            text.text = "";
            return;
        }

        int cut = textToDisplay.IndexOf('\n');

        if (cut < 0)
        {
            text.text = textToDisplay.Trim();
            return;
        }

        string title = textToDisplay.Substring(0, cut).Trim();
        string details = textToDisplay.Substring(cut + 1).Trim();

        text.text = title + "\n<size=85%>" + details + "</size>";
    }

    public void PlayerIsOverElement()
    {
        if (text != null)
            text.color = textHighlighgtColor;
    }

    public void PlayerPassElement()
    {
        if (text != null)
            text.color = textOriginalColor;
    }
}
