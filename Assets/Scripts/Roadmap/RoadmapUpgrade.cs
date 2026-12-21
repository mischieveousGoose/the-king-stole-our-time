using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RoadmapUpgrade : MonoBehaviour
{
    public float maxTimeReward;
    public float maxTimeCost;

    [Header("UI")]
    public TMP_Text buttonText;
    public TMP_Text buttonCostText;

    public TMP_Text timerText;
    public TMP_Text maxTimeText;

    void Start()
    {
        buttonText.text = $"+{maxTimeReward}s Max Time";
        buttonCostText.text = $"{maxTimeCost}s";
        UpdateTimer();
    }

    void UpdateTimer()
    {
        GameManager.Instance.runData.time = Mathf.Min(GameManager.Instance.runData.time, StatsManager.Instance.GetStat(StatType.MaxTime));
        timerText.text = (Mathf.Round(GameManager.Instance.runData.time * 10) / 10).ToString() + "s";
        maxTimeText.text = "/" + StatsManager.Instance.GetStat(StatType.MaxTime).ToString() + "s";
    }

    public void BuyUpgrade()
    {
        if (GameManager.Instance.runData.time < maxTimeCost) return;

        GameManager.Instance.runData.time -= maxTimeCost;
        List<StatModification> modification = new List<StatModification>();
        modification.Add(new StatModification(StatType.MaxTime, StatModificationType.Add, maxTimeReward));
        StatsManager.Instance.AddModifiers(modification);
        UpdateTimer();

    }

}
