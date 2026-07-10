using System;

[Serializable]
public class InventorySlot
{
    public int itemID;
    public int quantity;

    public InventorySlot(int itemID, int quantity)
    {
        this.itemID = itemID;
        this.quantity = quantity;
    }
}