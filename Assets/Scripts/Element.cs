using UnityEngine;

public class Element : MonoBehaviour
{
    [SerializeField] private float duration;
    [SerializeField] private bool requireCurrency;
    [SerializeField] private float currencyRequired;
    [SerializeField] private string textUnderElement;
    [SerializeField] private string textWhenDone;

    protected ElementText elementText;
    private Vector3 worldOffset;
    private bool PlayerOverElement;
    protected bool actionTaken;
    protected bool deactivateTemporary;
    private bool hasTriggeredOnce;

    private void Start()
    {
        worldOffset = new Vector3(0, -1.5f, 0);
        elementText = Instantiate(TextManager.Instace.ElementTextPrefab);
        elementText.transform.SetParent(transform);
        elementText.transform.localPosition = new Vector3(0 , -1);
        elementText.SetText(TextUnderElement);
    }
    public virtual void Spawn(float place)
    {
        
    }
    public virtual void ApplyElement()
    {

    }
    public virtual void onTriggerFirst()
    {

    }
    // Override to false to show textWhenDone yourself later (e.g. after a mini game).
    protected virtual bool ShowTextWhenDone => true;
    protected string TextWhenDone => textWhenDone;
    protected virtual string TextUnderElement => textUnderElement;
    // How much is paid when the action is done (only if requireCurrency).
    protected virtual float CurrencyToPay => currencyRequired;
    private async Awaitable WiatForTimer()
    {
        bool completed = await TimerBar.Instance.SetTimer(duration);
        Debug.Log(completed);
        if (completed)
        {
            ApplyElement();
            if (ShowTextWhenDone)
                TextManager.Instace.DisplayText(textWhenDone);

            actionTaken = true;
            SpriteRenderer  spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.enabled = false;
            Destroy(elementText.gameObject);
            if (requireCurrency)
            {
                Player.Instance.PayCurrency(CurrencyToPay);
                
            }
        }
            

    }
    private void TakeAction()
    {
        
        if (!PlayerOverElement) return;
        Debug.Log("action has taken");
        if (actionTaken || deactivateTemporary) return;
        if (requireCurrency && Player.Instance.currency < currencyRequired)
        {
            TextManager.Instace.DisplayText("ما معك مصاري بتكفي");
            return;
        }
        
        TimerBar.Instance.gameObject.SetActive(true);
        // The item can be taken and the timer starts: bend down to pick it up.
        Player.Instance.GetComponent<PlayerMovements>().BendForPickup();
        Vector3 worldPosition = transform.position + worldOffset;
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);
        Debug.Log("54654");
        TimerBar.Instance.transform.position = screenPosition;
        WiatForTimer();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        // elementText is destroyed once the action is taken (the trigger can re-fire after a mini game).
        if (elementText != null) elementText.PlayerIsOverElement();
        if (collision.TryGetComponent<Player>(out Player player))
        {
            PlayerOverElement = true;
            if (hasTriggeredOnce) return;
            onTriggerFirst();
            hasTriggeredOnce = true;
            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (elementText != null) elementText.PlayerPassElement();
        if (collision.TryGetComponent<Player>(out Player player))
        {
            PlayerOverElement = false;
            if (actionTaken)
            {
                Shelter shelterPoint = Instantiate(Player.Instance.GetComponent<PlayerMovements>().shelterPrefabe);
                shelterPoint.transform.position = this.transform.position;
                Destroy(this.gameObject);
            }
        }
    }
    private void OnEnable()
    {
        if(Player.Instance!= null)
            Player.Instance.GetComponent<PlayerMovements>().ActionPressed += TakeAction;
    }
    private void OnDisable()
    {
        if (Player.Instance != null)
            Player.Instance.GetComponent<PlayerMovements>().ActionPressed -= TakeAction;
    }
}
