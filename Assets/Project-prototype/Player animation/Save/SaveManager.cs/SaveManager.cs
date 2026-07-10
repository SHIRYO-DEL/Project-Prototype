using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private string savePath;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "save.json");
    }

    public void SavePlayerHealth(int health)
    {
        PlayerSaveData data = new PlayerSaveData();
        data.currentHealth = health;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Game Saved!");
    }

    public int LoadPlayerHealth()
    {
        if (!File.Exists(savePath))
            return 100; // Default health

        string json = File.ReadAllText(savePath);
        PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);

        return data.currentHealth;
    }
}