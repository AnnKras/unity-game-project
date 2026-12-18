using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class NpcTrigger : MonoBehaviour
{
    [SerializeField] private int locationIndex; // 0, 1 или 2
    [SerializeField] private List<HiddenObject> hiddenObjectsInLocation;

    private void OnMouseDown()
    {
        GameManager.Instance?.TalkToNpc(locationIndex, hiddenObjectsInLocation);
    }
}

[RequireComponent(typeof(Collider2D))]
public class LocationDoorTrigger : MonoBehaviour
{
    [SerializeField] private int targetLocationIndex; // куда ведёт дверь (0, 1 или 2)
    [SerializeField] private int requiredCompletedQuestIndex = -1; // -1 = открыта всегда, 0 = после квеста 1-й лок., 1 = после 2-й
    [SerializeField] private DialogueData lockedDialogue;

    private void OnMouseDown()
    {
        GameManager.Instance?.TryEnterLocationDoor(targetLocationIndex, requiredCompletedQuestIndex, lockedDialogue);
    }
}

[RequireComponent(typeof(Collider2D))]
public class ExitDoorTrigger : MonoBehaviour
{
    [SerializeField] private DialogueData lockedDialogue;

    private void OnMouseDown()
    {
        GameManager.Instance?.TryOpenExitDoor(lockedDialogue);
    }
}