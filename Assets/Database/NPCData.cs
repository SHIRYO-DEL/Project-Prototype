using UnityEngine;

[CreateAssetMenu(fileName = "New NPC", menuName = "Database/NPC")]
public class NPCData : ScriptableObject
{
    public int npcID;
    public string npcName;

    [TextArea]
    public string description;

    public Sprite portrait;
}