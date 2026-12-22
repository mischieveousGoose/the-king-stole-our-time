using UnityEngine;


[CreateAssetMenu(fileName = "Add Item Effect", menuName = "Custom/Choice Effects/Add Item Effect")]
public class AddItemEffect : ChoiceEffect
{
    public Item item;

    public override void Apply()
    {
        InventoryManager.Instance.AddItem(item);
    }
}
