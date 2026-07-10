using UnityEngine;

public class InventoryTest : MonoBehaviour
{
    private void Start()
    {
        InventoryManager.Instance.AddItem(1, 3);
    }
}