using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Health health;

    private void Awake()
    {
        if (enemyData == null)
        {
            Debug.LogError("EnemyData is not assigned!", this);
            return;
        }

        if (health == null)
        {
            health = GetComponent<Health>();
        }

        Debug.Log("Enemy: " + enemyData.enemyName);
        Debug.Log("Max Health: " + enemyData.maxHealth);
        Debug.Log("Damage: " + enemyData.damage);
        Debug.Log("Move Speed: " + enemyData.moveSpeed);
    }
}