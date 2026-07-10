using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public InventoryUI inventoryUI;


    public List<InventorySlot> inventory = new List<InventorySlot>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddItem(int itemID, int amount)
    {
        inventory.Add(new InventorySlot(itemID, amount));

        Debug.Log("Added new item: " +
            GameDatabase.Instance.GetItemByID(itemID).itemName);

        Debug.Log("inventoryUI = " + inventoryUI);

        if (inventoryUI != null)
        {
            Debug.Log("Calling Refresh()");
            inventoryUI.Refresh();
        }
        else
        {
            Debug.LogError("InventoryUI is NULL!");
        }
    }

    public bool RemoveItem(int itemID, int amount)
    {
        foreach (InventorySlot slot in inventory)
        {
            if (slot.itemID == itemID)
            {
                if (slot.quantity >= amount)
                {
                    slot.quantity -= amount;

                    if (slot.quantity <= 0)
                        inventory.Remove(slot);

                    return true;
                }

                return false;
            }
        }

        return false;
    }

    public bool HasItem(int itemID, int amount)
    {
        foreach (InventorySlot slot in inventory)
        {
            if (slot.itemID == itemID && slot.quantity >= amount)
                return true;
        }

        return false;
    }

    public int GetItemQuantity(int itemID)
    {
        foreach (InventorySlot slot in inventory)
        {
            if (slot.itemID == itemID)
                return slot.quantity;
        }

        return 0;
    }
}