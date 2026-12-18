using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text lineText;
    [SerializeField] private Image portraitImage;
    [SerializeField] private Button nextButton;

    private string[] _lines;
    private int _currentIndex;
    private Action _onComplete;

    public bool IsActive => panel != null && panel.activeSelf;

    private void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (nextButton != null) nextButton.onClick.AddListener(NextLine);
    }

    public void StartDialogue(DialogueData data, Action onComplete = null)
    {
        if (data == null || data.lines == null || data.lines.Length == 0)
        {
            onComplete?.Invoke();
            return;
        }

        _lines = data.lines;
        _currentIndex = 0;
        _onComplete = onComplete;

        if (speakerText != null) speakerText.text = data.speakerName;
        if (portraitImage != null)
        {
            portraitImage.sprite = data.portrait;
            portraitImage.gameObject.SetActive(data.portrait != null);
        }

        panel.SetActive(true);
        ShowCurrentLine();
    }

    public void NextLine()
    {
        _currentIndex++;
        if (_currentIndex < _lines.Length)
        {
            ShowCurrentLine();
        }
        else
        {
            CloseDialogue();
        }
    }

    private void ShowCurrentLine()
    {
        if (lineText != null) lineText.text = _lines[_currentIndex];
    }

    private void CloseDialogue()
    {
        panel.SetActive(false);
        Action callback = _onComplete;
        _onComplete = null;
        callback?.Invoke();
    }
}
