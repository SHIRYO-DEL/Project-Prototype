using UnityEngine;

public class DatabaseTest : MonoBehaviour
{
    private void Start()
    {
        ItemData item = GameDatabase.Instance.GetItemByID(1);

        if (item != null)
            Debug.Log("Item Found: " + item.itemName);

        EnemyData enemy = GameDatabase.Instance.GetEnemyByID(1);

        if (enemy != null)
            Debug.Log("Enemy Found: " + enemy.enemyName);
    }
}