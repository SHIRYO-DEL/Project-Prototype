using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Transform content;
    public GameObject inventoryItemPrefab;



    public void Refresh()
    {
        Debug.Log("Inventory UI Refresh");

        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        foreach (InventorySlot slot in InventoryManager.Instance.inventory)
        {
            GameObject item = Instantiate(inventoryItemPrefab, content);

            TextMeshProUGUI text = item.GetComponent<TextMeshProUGUI>();

            ItemData data = GameDatabase.Instance.GetItemByID(slot.itemID);

            text.text = data.itemName + " x" + slot.quantity;
        }
    }
}