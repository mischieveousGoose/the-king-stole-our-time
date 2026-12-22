using UnityEngine;

[CreateAssetMenu(menuName = "Custom/Items/Weapon Item")]
public class WeaponItem : Item, IOnGet
{
    public GameObject weaponPrefab;

    public void OnGet()
    {
        InventoryManager.Instance.AddWeapon(weaponPrefab);
    }
}
