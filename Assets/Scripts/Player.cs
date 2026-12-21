using System;
using System.Collections;
using RTLTMPro;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static Player Instance;
    public float currency => gold + syrianCurrency + dollars;
    private float gold;
    private float syrianCurrency;
    private float dollars;

    [SerializeField] private Image goldBar;
    [SerializeField] private Image dollarBar;
    [SerializeField] private Image syrianBar;
    [SerializeField] private float wholeDoury;
    [SerializeField] private float wholeDouryOutside;
    [Tooltip("The money loses this much gold every second, always (liras first, then dollars, then gold).")]
    [SerializeField] private float syrianLossPerSecond = 0.0119f;

    // The medicine for her mother secretly lowers the dowry (not shown on the bar).
    private float hiddenDowryDiscount;
    /// <summary>The dowry needed for the good ending (8 inside, 10 outside, minus the hidden discount).</summary>
    public float RequiredDowry => wholeDoury - hiddenDowryDiscount;
    public void LowerDowrySecretly(float amount) => hiddenDowryDiscount += amount;

    public TMP_FontAsset UIFont => deathFont;
    /// <summary>The game has reached an ending: no more damage or moving.</summary>
    public bool Frozen { get; private set; }

    [Header("Lives")]
    [SerializeField] private int maxLives = 3;
    [Tooltip("Optional: your own heart images. If empty, hearts are created at the bottom left (like the UI reference).")]
    [SerializeField] private Image[] hearts;
    [Tooltip("Heart picture (Drive UI/Layer 32 copy 3). Empty = Resources/UI/heart.")]
    [SerializeField] private Sprite heartSprite;
    [Tooltip("Seconds after a hit during which the player can't be hit again.")]
    [SerializeField] private float invulnerableTime = 1.5f;

    [Header("Death screen")]
    [Tooltip("Optional: your own death panel. If empty, a simple one is created.")]
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private TMP_FontAsset deathFont;
    [SerializeField] private string deathMessage = "متّ! انتهت اللعبة";
    [SerializeField] private string restartHint = "اضغط R لإعادة المحاولة";

    public int Lives { get; private set; }
    public bool IsDead { get; private set; }
    public event Action<int> LivesChanged;
    public event Action Died;

    private float invulnerableUntil;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        Instance = this;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        DisplayCurrency();

        Lives = maxLives;
        if (hearts == null || hearts.Length == 0) BuildHeartsUI();
        if (deathScreen != null) deathScreen.SetActive(false);
        DisplayLives();
    }

    private void Update()
    {
        LoseSyrianValue();
        if (IsDead && Input.GetKeyDown(KeyCode.R))
            GameRestart.Restart();
    }

    public void TakeDamage(int amount = 1)
    {
        if (IsDead || Frozen || Time.time < invulnerableUntil) return;

        Lives = Mathf.Max(0, Lives - amount);
        invulnerableUntil = Time.time + invulnerableTime;
        DisplayLives();
        LivesChanged?.Invoke(Lives);

        if (Lives <= 0)
            Die();
        else if (spriteRenderer != null)
            StartCoroutine(HitFlash());
    }

    private void Die()
    {
        GameOver(deathMessage);
    }

    /// <summary>Ends the game with a message on the death screen (e.g. drowned at sea).</summary>
    public void GameOver(string message)
    {
        if (IsDead) return;
        IsDead = true;
        deathMessage = message;
        if (Bombing.Instance != null) Bombing.Instance.stopBombing = true;
        if (GameManager.Instance != null) GameManager.Instance.EndGame();
        else if (TryGetComponent(out PlayerMovements movement)) movement.enabled = false;

        if (deathScreen == null) BuildDeathScreen();
        deathScreen.SetActive(true);
        Died?.Invoke();
    }

    /// <summary>Stops the game for an ending screen (shown by <see cref="Endings"/>).</summary>
    public void StopForEnding()
    {
        Frozen = true;
        if (Bombing.Instance != null) Bombing.Instance.stopBombing = true;
        if (GameManager.Instance != null) GameManager.Instance.EndGame();
        else if (TryGetComponent(out PlayerMovements movement)) movement.enabled = false;
    }

    // Always loses 0.0119 gold a second, whether liras were collected or not.
    private void LoseSyrianValue()
    {
        if (IsDead || Frozen || currency <= 0f) return;
        PayCurrency(Mathf.Min(currency, syrianLossPerSecond * Time.deltaTime));
    }

    /// <summary>Outside the country the dowry is wholeDouryOutside (10) instead of wholeDoury (8).</summary>
    public void UseOutsideDowry()
    {
        wholeDoury = wholeDouryOutside;
        DisplayCurrency();
    }

    private IEnumerator HitFlash()
    {
        Color original = spriteRenderer.color;
        while (Time.time < invulnerableUntil && !IsDead)
        {
            spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 0.5f);
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = original;
            yield return new WaitForSeconds(0.1f);
        }
        spriteRenderer.color = original;
    }

    private void DisplayLives()
    {
        if (hearts == null) return;
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;
            hearts[i].enabled = i < Lives; // a lost heart disappears
        }
    }

    private Canvas uiCanvas;

    private Canvas GetUICanvas()
    {
        if (uiCanvas != null) return uiCanvas;
        var go = new GameObject("Lives UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        uiCanvas = go.GetComponent<Canvas>();
        uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        uiCanvas.sortingOrder = 100;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        return uiCanvas;
    }

    private void BuildHeartsUI()
    {
        Canvas canvas = GetUICanvas();
        hearts = new Image[maxLives];
        if (heartSprite == null) heartSprite = Resources.Load<Sprite>("UI/heart");
        if (heartSprite == null) { Debug.LogWarning("Player: missing Resources/UI/heart"); return; }
        // Own size (88x78 at 1080p), bottom left, like the UI reference.
        Vector2 size = heartSprite.rect.size;
        const float spacing = 16f, margin = 50f;
        for (int i = 0; i < maxLives; i++)
        {
            var go = new GameObject("Heart " + (i + 1), typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvas.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 0f);
            rt.sizeDelta = size;
            // Heart 1 is the leftmost, so the rightmost heart is lost first.
            rt.anchoredPosition = new Vector2(margin + i * (size.x + spacing), margin);
            var img = go.GetComponent<Image>();
            img.sprite = heartSprite;
            img.preserveAspect = true;
            hearts[i] = img;
        }
    }

    private void BuildDeathScreen()
    {
        Canvas canvas = GetUICanvas();

        deathScreen = new GameObject("Death Screen", typeof(RectTransform), typeof(Image));
        deathScreen.transform.SetParent(canvas.transform, false);
        var rt = (RectTransform)deathScreen.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        deathScreen.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

        // Killed by the bombing: the death picture (Drive endings/18), whole and at its own size.
        var picture = Resources.Load<Sprite>("Endings/18");
        if (picture != null)
        {
            var pictureCanvas = new GameObject("Death Picture", typeof(Canvas), typeof(CanvasScaler));
            // Its own top canvas (a canvas inside another one would ignore the 1920x1080 scaling).
            var c = pictureCanvas.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 200;
            var scaler = pictureCanvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var back = new GameObject("Black", typeof(RectTransform), typeof(Image));
            back.transform.SetParent(pictureCanvas.transform, false);
            var brt = (RectTransform)back.transform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.offsetMin = brt.offsetMax = Vector2.zero;
            back.GetComponent<Image>().color = Color.black;

            var img = new GameObject("Picture 18", typeof(RectTransform), typeof(Image));
            img.transform.SetParent(pictureCanvas.transform, false);
            var irt = (RectTransform)img.transform;
            irt.anchorMin = irt.anchorMax = irt.pivot = new Vector2(0.5f, 0.5f);
            irt.sizeDelta = picture.rect.size;
            img.GetComponent<Image>().sprite = picture;

            // Only the restart hint, under the picture's own words.
            var hint = new GameObject("Restart Hint", typeof(RectTransform));
            hint.transform.SetParent(pictureCanvas.transform, false);
            var hrt = (RectTransform)hint.transform;
            hrt.anchorMin = hrt.anchorMax = hrt.pivot = new Vector2(0.5f, 0.5f);
            hrt.sizeDelta = new Vector2(1600f, 60f);
            hrt.anchoredPosition = new Vector2(0f, -480f);
            var text = hint.AddComponent<RTLTextMeshPro>();
            if (deathFont != null) text.font = deathFont;
            text.fontSize = 36f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(1f, 1f, 1f, 0.6f);
            text.text = restartHint;
            return;
        }

        AddDeathText(deathMessage, 110f, new Vector2(0f, 60f));
        AddDeathText(restartHint, 50f, new Vector2(0f, -80f));
    }

    private void AddDeathText(string message, float fontSize, Vector2 position)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(deathScreen.transform, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1600f, 200f);
        rt.anchoredPosition = position;

        var text = go.AddComponent<RTLTextMeshPro>();
        if (deathFont != null) text.font = deathFont;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.text = message;
    }

    public void GainCurrency(currencyType type, float value)
    {
        switch (type)
        {
            case currencyType.Gold:
                gold += value;
                break;
            case currencyType.Dollars:
                dollars += value;
                break;
            case currencyType.Syrian:
                syrianCurrency += value;
                break;
        }

        DisplayCurrency();

    }

    private void DisplayCurrency()
    {
        goldBar.fillAmount = gold / wholeDoury;
        dollarBar.fillAmount = (dollars + gold) / wholeDoury;
        syrianBar.fillAmount = (syrianCurrency + dollars + gold) / wholeDoury;
    }
    public void convertCurrencyToGold()
    {
        gold += syrianCurrency + dollars;
        dollars = 0;
        syrianCurrency = 0;
        DisplayCurrency();
    }

    public bool StealAllDollars()
    {
        if (dollars == 0) return false;
        dollars = 0;
        DisplayCurrency();
        return true;
    }

    public void PayCurrency(float value)
    {
        if (syrianCurrency > value)
        {

            syrianCurrency -= value;
        }
        else
        {
            value -= syrianCurrency;
            syrianCurrency = 0;
            if (dollars > value)
            {
                dollars -= value;
            }
            else
            {
                value -= dollars;
                dollars = 0;
                gold = Mathf.Max(0f, gold - value);
            }

        }
        DisplayCurrency();
    }
}
