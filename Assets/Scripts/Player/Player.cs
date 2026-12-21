using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float maxTime;
    float timer;

    public Rank rank;

    public TMP_Text timerText;
    public TMP_Text maxTimeText;


    void Start()
    {
        timer = GameManager.Instance.runData.time;
        maxTime = StatsManager.Instance.GetStat(StatType.MaxTime);
    }

    public float GetTime() { return timer; }

    void Update()
    {
        timer -= Time.deltaTime;
        timerText.text = (Mathf.Round(timer * 10) / 10).ToString("N1") + "s";
        maxTimeText.text = "/" + maxTime.ToString() + "s";

        if (timer <= 0)
        {
            FindFirstObjectByType<TimeManager>().Lose();
        }

        timer = Mathf.Min(maxTime, timer);
    }

    public void AddTime(float amount)
    {
        timer += amount;
    }
}
