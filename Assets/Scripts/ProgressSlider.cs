using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Distance bar at the top of the screen (like the UI reference): the bar fills and the groom's face
/// moves from the left toward her house on the right, following GameManager.playerProgress.
/// Pictures come from Resources/UI (progress bar, progress face, progress house).
/// </summary>
public class ProgressSlider : MonoBehaviour
{
    [SerializeField] private float topMargin = 70f;
    [Tooltip("The empty part of the bar.")]
    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.35f);

    private Image fill;
    private RectTransform face;
    private RectTransform bar;

    private void Start()
    {
        Sprite barSprite = Resources.Load<Sprite>("UI/progress bar");
        Sprite faceSprite = Resources.Load<Sprite>("UI/progress face");
        Sprite houseSprite = Resources.Load<Sprite>("UI/progress house");

        var canvasGo = new GameObject("Progress UI", typeof(Canvas), typeof(CanvasScaler));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        bar = NewImage("Bar Back", canvas.transform, barSprite, emptyColor);
        bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 1f);
        bar.pivot = new Vector2(0.5f, 0.5f);
        bar.sizeDelta = Size(barSprite, new Vector2(673f, 35f)); // pictures at their own size
        bar.anchoredPosition = new Vector2(0f, -topMargin);

        var fillRt = NewImage("Bar Fill", bar, barSprite, Color.white);
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = fillRt.offsetMax = Vector2.zero;
        fill = fillRt.GetComponent<Image>();
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = 0f;

        var house = NewImage("House", bar, houseSprite, Color.white);
        house.anchorMin = house.anchorMax = new Vector2(1f, 0.5f);
        house.sizeDelta = Size(houseSprite, new Vector2(76f, 79f));
        house.anchoredPosition = new Vector2(house.sizeDelta.x * 0.5f, 0f);

        face = NewImage("Face", bar, faceSprite, Color.white);
        face.anchorMin = face.anchorMax = new Vector2(0f, 0.5f);
        face.sizeDelta = Size(faceSprite, new Vector2(64f, 73f));
    }

    private void Update()
    {
        if (fill == null || GameManager.Instance == null) return;
        float progress = Mathf.Clamp01(GameManager.Instance.playerProgress);
        fill.fillAmount = progress;
        face.anchoredPosition = new Vector2(progress * bar.rect.width, 0f);
    }

    private static Vector2 Size(Sprite sprite, Vector2 fallback) => sprite != null ? sprite.rect.size : fallback;

    private static RectTransform NewImage(string name, Transform parent, Sprite sprite, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.preserveAspect = false;
        img.raycastTarget = false;
        return (RectTransform)go.transform;
    }
}
