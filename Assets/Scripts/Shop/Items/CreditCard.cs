using UnityEngine;

[CreateAssetMenu(menuName = "Custom/Items/Credit Card")]
public class CreditCard : Item, IOnGet, IOnRoundEnd
{
    public float initialReward;
    public float costPerRound;

    public void OnGet()
    {
        GameManager.Instance.runData.time += initialReward;
    }

    public void OnRoundEnd(Player player)
    {
        player.AddTime(-costPerRound);
    }
}
