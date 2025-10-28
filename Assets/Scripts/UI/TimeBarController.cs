using UnityEngine;
using UnityEngine.UI;

public class TimeBarController : MonoBehaviour
{
    public BossRushManager bossRushManager;

    private Slider timeSlider;

    [Header("Time Settings")]
    public float sequenceTime = 5.0f;
    private float timeRemaining;

    private void Awake()
    {
        timeSlider = GetComponent<Slider>();
    }

    void Update()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timeSlider.value = timeRemaining;

            if (timeRemaining <= 0)
            {
                TimeUp();
            }
        }
    }

    public void InitializeTimer()
    {
        timeRemaining = sequenceTime;
        timeSlider.maxValue = sequenceTime;
        timeSlider.value = sequenceTime;
    }

    private void TimeUp()
    {
        timeRemaining = 0;

        if (bossRushManager != null)
        {
            bossRushManager.HandleTimeOut();
        }
    }

    public void StopTimer()
    {
        timeRemaining = -1f;
    }
}