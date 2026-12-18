using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Locations")]
    [SerializeField] private List<GameObject> locationRoots; // 0: Hub/Room 1, 1: Room 2, 2: Room 3
    [SerializeField] private List<LocationData> locationDatas;

    [Header("Systems & UI")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private HiddenObjectManager hiddenObjectManager;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text timerText;

    public bool HasKey { get; private set; }
    public bool IsFinished { get; private set; }
    public float ElapsedTime { get; private set; }
    public int CurrentLocationIndex { get; private set; }

    private readonly HashSet<int> _completedQuests = new HashSet<int>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        if (winPanel != null) winPanel.SetActive(false);
    }

    private void Start()
    {
        SwitchLocation(0);
    }

    private void Update()
    {
        if (!IsFinished)
        {
            ElapsedTime += Time.deltaTime;
            if (timerText != null)
            {
                timerText.text = $"Время: {ElapsedTime:0.0} с";
            }
        }
    }

    public bool IsQuestCompleted(int locationIndex) => _completedQuests.Contains(locationIndex);

    public void SwitchLocation(int targetIndex)
    {
        if (targetIndex < 0 || targetIndex >= locationRoots.Count) return;

        CurrentLocationIndex = targetIndex;
        for (int i = 0; i < locationRoots.Count; i++)
        {
            if (locationRoots[i] != null)
                locationRoots[i].SetActive(i == targetIndex);
        }
    }

    public void TalkToNpc(int npcLocationIndex, List<HiddenObject> sceneHiddenObjects, DialogueData lockedOrBusyDialogue = null)
    {
        if (IsFinished || dialogueManager == null || dialogueManager.IsActive) return;

        LocationData loc = locationDatas[npcLocationIndex];

        if (_completedQuests.Contains(npcLocationIndex))
        {
            dialogueManager.StartDialogue(loc.afterQuestDialogue);
            return;
        }

        dialogueManager.StartDialogue(loc.introDialogue, () =>
        {
            hiddenObjectManager.StartQuest(loc.targets, sceneHiddenObjects, () =>
            {
                OnQuestCompleted(npcLocationIndex);
            });
        });
    }

    private void OnQuestCompleted(int completedLocationIndex)
    {
        _completedQuests.Add(completedLocationIndex);
        LocationData loc = locationDatas[completedLocationIndex];

        if (completedLocationIndex == 2) 
        {
            HasKey = true;
        }

        dialogueManager.StartDialogue(loc.afterQuestDialogue);
    }

    public void TryEnterLocationDoor(int targetLocationIndex, int requiredCompletedQuestIndex, DialogueData lockedDialogue)
    {
        if (IsFinished || (dialogueManager != null && dialogueManager.IsActive)) return;

        bool canEnter = requiredCompletedQuestIndex < 0 || _completedQuests.Contains(requiredCompletedQuestIndex);
        if (canEnter)
        {
            SwitchLocation(targetLocationIndex);
        }
        else if (dialogueManager != null && lockedDialogue != null)
        {
            dialogueManager.StartDialogue(lockedDialogue);
        }
    }

    public void TryOpenExitDoor(DialogueData lockedDialogue)
    {
        if (IsFinished || (dialogueManager != null && dialogueManager.IsActive)) return;

        if (HasKey)
        {
            IsFinished = true;
            if (winPanel != null) winPanel.SetActive(true);
        }
        else if (dialogueManager != null && lockedDialogue != null)
        {
            dialogueManager.StartDialogue(lockedDialogue);
        }
    }
}
