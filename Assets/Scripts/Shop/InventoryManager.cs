using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public List<Item> inventory = new List<Item>();

    public GameObject primaryWeapon, secondaryWeapon;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    void OnEnable()
    {
        GameManager.Instance.OnReset += ResetInventory;
    }

    void OnDisable()
    {
        GameManager.Instance.OnReset -= ResetInventory;
    }

    void ResetInventory()
    {
        inventory = new List<Item>();
    }

    public List<T> GetInterfaceList<T>()
    {
        List<T> output = new List<T>();
        foreach (Item item in inventory)
        {
            if (item is T interfaceObj)
                output.Add(interfaceObj);
        }

        return output;
    }

    public void AddItem(Item item)
    {
        if (item is IOnGet onGet)
        {
            onGet.OnGet();
        }

        if (!(item is WeaponItem))
        {
            inventory.Add(item);
        }
    }

    public void RemoveItemAt(int index)
    {
        if (inventory[index] is IOnRemove onRemove)
        {
            onRemove.OnRemove();
        }

        inventory.RemoveAt(index);
    }

    public void AddWeapon(GameObject weapon)
    {
        if (primaryWeapon == null)
        {
            primaryWeapon = weapon;
        }
        else if (secondaryWeapon == null)
        {
            secondaryWeapon = weapon;
        }

    }
}
