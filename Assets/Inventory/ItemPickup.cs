using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData itemData;
    public int amount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        Debug.Log("InventoryManager.Instance = " + InventoryManager.Instance);
        Debug.Log("itemData = " + itemData);

        if (InventoryManager.Instance == null || itemData == null)
            return;

        InventoryManager.Instance.AddItem(itemData.itemID, amount);
        Debug.Log("Picked up: " + itemData.itemName);

        Destroy(gameObject);
    }
}