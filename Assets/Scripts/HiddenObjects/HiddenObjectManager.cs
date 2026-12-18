using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HiddenObjectManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject questHudPanel;
    [SerializeField] private TMP_Text progressText;

    private readonly HashSet<string> _targetIds = new HashSet<string>();
    private readonly List<HiddenObject> _activeObjects = new List<HiddenObject>();
    private Action _onAllFound;
    private bool _questActive;

    private void Awake()
    {
        if (questHudPanel != null) questHudPanel.SetActive(false);
    }

    public void StartQuest(HiddenObjectData[] targets, List<HiddenObject> sceneObjects, Action onAllFound)
    {
        _targetIds.Clear();
        _activeObjects.Clear();
        _onAllFound = onAllFound;
        _questActive = true;

        foreach (var target in targets)
        {
            if (target != null) _targetIds.Add(target.id);
        }

        foreach (var obj in sceneObjects)
        {
            if (obj == null || obj.Data == null) continue;
            if (_targetIds.Contains(obj.Data.id))
            {
                obj.Init(this);
                _activeObjects.Add(obj);
            }
            else
            {
                obj.gameObject.SetActive(false);
            }
        }

        if (questHudPanel != null) questHudPanel.SetActive(true);
        UpdateProgressUI();
    }

    public void TryCollect(HiddenObject obj)
    {
        if (!_questActive || obj == null || obj.Data == null) return;

        if (_targetIds.Remove(obj.Data.id))
        {
            obj.MarkAsFound();
            UpdateProgressUI();

            if (_targetIds.Count == 0)
            {
                CompleteQuest();
            }
        }
    }

    private void UpdateProgressUI()
    {
        if (progressText != null)
        {
            progressText.text = $"Осталось найти: {_targetIds.Count}";
        }
    }

    private void CompleteQuest()
    {
        _questActive = false;
        if (questHudPanel != null) questHudPanel.SetActive(false);

        Action callback = _onAllFound;
        _onAllFound = null;
        callback?.Invoke();
    }
}