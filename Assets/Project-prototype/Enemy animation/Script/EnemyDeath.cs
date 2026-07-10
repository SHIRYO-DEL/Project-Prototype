using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private GameObject itemPickupPrefab;

    public void DestroyEnemy()
    {
        if (Random.Range(0f, 100f) <= enemyData.dropChance)
        {
            GameObject pickup = Instantiate(itemPickupPrefab, transform.position, Quaternion.identity);

            ItemPickup item = pickup.GetComponent<ItemPickup>();
            item.itemData = enemyData.dropItem;

            Debug.Log(enemyData.enemyName + " dropped " + enemyData.dropItem.itemName);
        }

        Destroy(gameObject);
    }
}