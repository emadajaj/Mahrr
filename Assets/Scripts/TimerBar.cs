using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TimerBar : MonoBehaviour
{
    [SerializeField] private Image circularBar;
    private bool stopTimer;
    private float remainingTime;
    public static TimerBar Instance;
    private void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            stopTimer = true;
        }
    }
    public async Awaitable<bool> SetTimer(float duration)
    {
        stopTimer = false;
        remainingTime = duration;
        circularBar.fillAmount = 0f;

        while (remainingTime > 0f && !stopTimer)
        {
            remainingTime -= Time.deltaTime;
            circularBar.fillAmount = Mathf.Clamp01(1f - (remainingTime / duration));
            await Awaitable.NextFrameAsync();
        }
        gameObject.SetActive(false);
        return !stopTimer;
    }

    

    public void StopTimer()
    {
        stopTimer = true;
    }
}
