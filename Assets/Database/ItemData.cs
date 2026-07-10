using UnityEngine;

public enum ItemType
{
    Consumable,
    Weapon,
    Armor,
    Quest,
    Material
}

[CreateAssetMenu(fileName = "New Item", menuName = "Database/Item")]
public class ItemData : ScriptableObject
{
    public int itemID;
    public string itemName;
    [TextArea] public string description;

    public ItemType itemType;

    public Sprite icon;

    public int price;

    public bool stackable = true;
    public int maxStack = 99;
}