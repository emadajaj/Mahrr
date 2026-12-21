using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The label over an element, like the UI reference (Drive UI/ريفرنس الUI): the rounded panel
/// (Rectangle 1 copy) with the name in green on the first line and the details on the second,
/// and the green arrow (Triangle 1 copy) under it pointing at the element. Pictures at their own size.
/// </summary>
public class ElementText : MonoBehaviour
{
    [SerializeField] private Color textOriginalColor = new Color(0.36f, 0.78f, 0.22f);
    [SerializeField] private Color textHighlighgtColor = new Color(0.55f, 0.95f, 0.35f);
    [SerializeField] private TMP_Text text;

    private const float PixelsPerUnit = 279f; // same as the world art
    private const float Gap = 8f / PixelsPerUnit; // between the panel and the arrow
    private Transform canvasRoot;

    private void Awake()
    {
        BuildLook();
    }

    private void BuildLook()
    {
        var panelSprite = Resources.Load<Sprite>("UI/Rectangle 1 copy");
        var arrowSprite = Resources.Load<Sprite>("UI/Triangle 1 copy");
        if (panelSprite == null || arrowSprite == null || text == null) return;

        // Hide anything else the old prefab drew (only the text is kept).
        foreach (var graphic in GetComponentsInChildren<Graphic>(true))
            if (graphic != text) graphic.enabled = false;

        // Everything goes on the label's world-space canvas (the text's parent).
        canvasRoot = text.canvas != null ? text.canvas.transform : text.rectTransform.parent;

        Vector2 arrowSize = arrowSprite.rect.size / PixelsPerUnit;
        Vector2 panelSize = panelSprite.rect.size / PixelsPerUnit;

        // The label's origin is the arrow's tip, just above the element.
        var arrow = NewImage("Arrow", arrowSprite, arrowSize);
        arrow.anchoredPosition = new Vector2(0f, arrowSize.y * 0.5f);

        var panel = NewImage("Panel", panelSprite, panelSize);
        panel.anchoredPosition = new Vector2(0f, arrowSize.y + Gap + panelSize.y * 0.5f);

        // The text inside the panel.
        var rt = text.rectTransform;
        rt.SetParent(panel, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(12f, 8f) / PixelsPerUnit;
        rt.offsetMax = -new Vector2(12f, 8f) / PixelsPerUnit;
        rt.localScale = Vector3.one;
        text.enableAutoSizing = true;
        // Big green text (shrinks only if it doesn't fit in the panel).
        text.fontSizeMin = 0.06f;
        text.fontSizeMax = 54f / PixelsPerUnit;
        text.alignment = TextAlignmentOptions.Center;
        text.color = textOriginalColor;
        text.fontStyle = FontStyles.Bold;
        TextOutlines.Apply(text, 0.28f, new Color32(20, 55, 15, 255));
    }

    private RectTransform NewImage(string name, Sprite sprite, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(canvasRoot, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return rt;
    }

    /// <summary>First line is the name, the rest are the details (smaller), like the reference.</summary>
    public void SetText(string textToDispaly)
    {
        if (string.IsNullOrEmpty(textToDispaly)) { text.text = ""; return; }
        int cut = textToDispaly.IndexOf('\n');
        if (cut < 0) { text.text = textToDispaly.Trim(); return; }
        string title = textToDispaly.Substring(0, cut).Trim();
        string details = textToDispaly.Substring(cut + 1).Trim();
        text.text = title + "\n<size=85%>" + details + "</size>";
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
