using MiniGames;
using UnityEngine;

/// <summary>
/// The sea smuggler. After the timer: sometimes he asks for more gold than agreed.
/// If the player can't pay he throws them into the sea (game over). Otherwise the Boat
/// mini game opens; drowning ends the game, arriving moves the player to the outside world.
/// </summary>
public class Smuggler : Element
{
    [Header("Smuggler")]
    [Tooltip("Chance he asks for more gold than currencyRequired.")]
    [Range(0f, 1f)] [SerializeField] private float raisePriceChance = 0.35f;
    [SerializeField] private float raisedPrice = 3f;
    [SerializeField] private string miniGameScene = "Boat";
    [Tooltip("Years the crossing adds to the date.")]
    [SerializeField] private float seaYears = 3f;

    [Header("Texts")]
    [SerializeField] private string textWhenRaisedAndPaid = "طلب 3 دهب بدل 2 بس وصلك عالغربة، وصار المهر 10 ليرات دهب";
    [SerializeField] private string textCantPayRaise = "طلع المهرب ابن حرام وطلب 3 دهبات ولأنو ما معك زتك بالبحر";
    [SerializeField] private string textDrowned = "ما قدرت تتوازن ووقعت من القارب وغرقت";

    private bool raisedPriceAsked;

    protected override bool ShowTextWhenDone => false;
    // Nothing is paid if he threw the player into the sea.
    protected override float CurrencyToPay =>
        Player.Instance.IsDead ? 0f : (raisedPriceAsked ? raisedPrice : base.CurrencyToPay);

    public override void ApplyElement()
    {
        raisedPriceAsked = Random.value < raisePriceChance;

        if (raisedPriceAsked && Player.Instance.currency < raisedPrice)
        {
            // He wanted more than the player has: thrown into the sea.
            Player.Instance.GameOver(textCantPayRaise);
            return;
        }

        MiniGameLoader.OnMiniGameFinished += OnBoatFinished;
        MiniGameLoader.Open(miniGameScene);

        if (!MiniGameLoader.IsRunning)
        {
            // Could not open (e.g. scene missing from Build Settings): treat as a safe crossing.
            MiniGameLoader.OnMiniGameFinished -= OnBoatFinished;
            Arrive();
        }
    }

    private void OnBoatFinished(string game, int result)
    {
        if (game != miniGameScene) return;
        MiniGameLoader.OnMiniGameFinished -= OnBoatFinished;

        // The Boat game returns -1 when the player fell into the sea.
        if (result < 0)
            Player.Instance.GameOver(textDrowned);
        else
            Arrive();
    }

    private void Arrive()
    {
        string message = raisedPriceAsked ? textWhenRaisedAndPaid : TextWhenDone;
        GameManager.Instance.GoOutside(seaYears * 12f);
        TextManager.Instace.DisplayText(message);
    }
}
