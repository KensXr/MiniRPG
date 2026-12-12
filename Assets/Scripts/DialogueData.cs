using UnityEngine;

[CreateAssetMenu(fileName = "Dialogue", menuName = "MiniRPG/Dialogue")]
public class DialogueData : ScriptableObject
{
    public string speakerName;
    [TextArea] public string[] lines;
}
