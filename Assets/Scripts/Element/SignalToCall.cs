using MiniGames;
using UnityEngine;

public class SignalToCall : Element
{
    public enum CallType
    {
        /// <summary>Place with signal: opens the DrunkWifi mini game, the call only counts on a win.</summary>
        SignalPlace,
        /// <summary>Message with the driver: counts right away, and won't appear once a Wi-Fi call succeeded.</summary>
        DriverMessage
    }

    [SerializeField] private CallType callType = CallType.DriverMessage;
    [SerializeField] private string miniGameScene = "DrunkWifi";
    [SerializeField] private string textWhenLost = "راحت التغطية، ما قدرت تحكي معها";

    // Outside the country there is no signal mini game: the call just counts.
    private bool UsesMiniGame => callType == CallType.SignalPlace && !PlayerStats.Instance.IsOutside;

    // With the mini game, the done text is shown after it, depending on the result.
    protected override bool ShowTextWhenDone => !UsesMiniGame;

    public override void Spawn(float place)
    {
        base.Spawn(place);
        if (callType == CallType.DriverMessage && PlayerStats.Instance != null && PlayerStats.Instance.ConnectedOverWifi)
            Destroy(gameObject);
    }

    public override void ApplyElement()
    {
        if (!UsesMiniGame)
        {
            CountCall();
            return;
        }

        MiniGameLoader.OnMiniGameFinished += OnMiniGameFinished;
        MiniGameLoader.Open(miniGameScene);

        if (!MiniGameLoader.IsRunning)
        {
            // Could not open (e.g. scene missing from Build Settings): fall back to the old behaviour.
            MiniGameLoader.OnMiniGameFinished -= OnMiniGameFinished;
            CountCall();
            TextManager.Instace.DisplayText(TextWhenDone);
        }
    }

    private void OnMiniGameFinished(string game, int score)
    {
        if (game != miniGameScene) return;
        MiniGameLoader.OnMiniGameFinished -= OnMiniGameFinished;

        bool won = score >= 100;
        if (won)
        {
            CountCall();
            PlayerStats.Instance.ConnectedOverWifi = true;
            RemoveDriverMessages();
            TextManager.Instace.DisplayText(TextWhenDone);
        }
        else
        {
            TextManager.Instace.DisplayText(textWhenLost);
        }
    }

    private static void CountCall()
    {
        PlayerStats.Instance.hasCalledHer += 1;
    }

    private static void RemoveDriverMessages()
    {
        foreach (SignalToCall element in FindObjectsByType<SignalToCall>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (element.callType == CallType.DriverMessage && !element.actionTaken)
                Destroy(element.gameObject);
        }
    }
}
