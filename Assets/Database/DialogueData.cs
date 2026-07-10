using UnityEngine;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Database/Dialogue")]
public class DialogueData : ScriptableObject
{
    public int dialogueID;

    [TextArea(3, 10)]
    public string[] dialogueLines;
}