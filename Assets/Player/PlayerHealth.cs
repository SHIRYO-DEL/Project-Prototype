using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    private void Start()
    {
        currentHealth = SaveManager.Instance.LoadPlayerHealth();

        Debug.Log("Loaded HP: " + currentHealth);
    }

    private void Update()
    {
        // Press H to take 10 damage
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        SaveManager.Instance.SavePlayerHealth(currentHealth);

        Debug.Log("Current HP: " + currentHealth);
    }
}