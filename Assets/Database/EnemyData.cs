using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "Database/Enemy")]
public class EnemyData : ScriptableObject
{
    public int enemyID;
    public string enemyName;

    public float maxHealth;
    public float damage;
    public float moveSpeed;

    public int experienceReward;
    public int goldReward;

    [Header("Drops")]
    public ItemData dropItem;
    [Range(0, 100)]
    public float dropChance = 100f;
}
