using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Game/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    public string speakerName;
    public Sprite portrait;
    [TextArea(2, 5)]
    public string[] lines;
}

[CreateAssetMenu(fileName = "HiddenObjectData", menuName = "Game/Hidden Object Data")]
public class HiddenObjectData : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
}

[CreateAssetMenu(fileName = "LocationData", menuName = "Game/Location Data")]
public class LocationData : ScriptableObject
{
    public int locationIndex;
    public DialogueData introDialogue;
    public DialogueData afterQuestDialogue;
    public HiddenObjectData[] targets;
}
