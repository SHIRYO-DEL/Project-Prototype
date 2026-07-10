using UnityEngine;

[CreateAssetMenu(fileName = "New Lesson", menuName = "Database/Lesson")]
public class LessonData : ScriptableObject
{
    public int lessonID;

    public string lessonTitle;

    [TextArea]
    public string lessonContent;
}