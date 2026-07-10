using UnityEngine;

public class GameDatabase : MonoBehaviour
{
    public static GameDatabase Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public ItemData[] items;
    public EnemyData[] enemies;
    public NPCData[] npcs;
    public QuestData[] quests;
    public DialogueData[] dialogues;
    public LessonData[] lessons;

    // ---------- GAMITTTTTT ----------
    public ItemData GetItemByID(int id)
    {
        foreach (ItemData item in items)
        {
            if (item.itemID == id)
                return item;
        }

        return null;
    }

    // ---------- KALABAN HAYPPPP ----------
    public EnemyData GetEnemyByID(int id)
    {
        foreach (EnemyData enemy in enemies)
        {
            if (enemy.enemyID == id)
                return enemy;
        }

        return null;
    }

    // ---------- NPC ----------
    public NPCData GetNPCByID(int id)
    {
        foreach (NPCData npc in npcs)
        {
            if (npc.npcID == id)
                return npc;
        }

        return null;
    }

    // ---------- QUEST ----------
    public QuestData GetQuestByID(int id)
    {
        foreach (QuestData quest in quests)
        {
            if (quest.questID == id)
                return quest;
        }

        return null;
    }
}