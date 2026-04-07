// QuestionData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "Question", menuName = "Quiz/Question")]
public class QuestionData : ScriptableObject
{
    public string layerName; // e.g., "Skeletal", "Muscular", etc.
    public string question;
    public string[] options; // Length = 4 recommended
    public int correctAnswerIndex;
}
