using UnityEngine;

[CreateAssetMenu(fileName = "New Quest", menuName = "Database/Quest")]
public class QuestData : ScriptableObject
{
    public int questID;

    public string questName;

    [TextArea]
    public string description;

    public int rewardGold;

    public int rewardExperience;
}