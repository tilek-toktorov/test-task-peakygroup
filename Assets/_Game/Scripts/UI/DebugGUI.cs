using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DebugGUI : MonoBehaviour
{
    [SerializeField] private DebugController _debugController;

    [Header("Buttons")]
    [SerializeField] private Button _addRandomQuestButton;
    [SerializeField] private Button _completeRandomQuestButton,
        _completeLastQuestButton,
        _removeRandomQuestButton,
        _removeLastQuestButton;

    // adding button listeners in the runtime
    // so we could see the references in the code
    void Start()
    {
        _addRandomQuestButton.onClick.AddListener(AddRandomQuestButton);
        _completeRandomQuestButton.onClick.AddListener(CompleteRandomQuestButton);
        _completeLastQuestButton.onClick.AddListener(CompleteLastQuestButton);
        _removeRandomQuestButton.onClick.AddListener(RemoveRandomQuestButton);
        _removeLastQuestButton.onClick.AddListener(RemoveLastQuestButton);
    }
    
    private void AddRandomQuestButton()
    {
        _debugController.AddRandomQuest();
    }

    private void CompleteRandomQuestButton()
    {
        _debugController.CompleteRandomQuest();
    }

    private void CompleteLastQuestButton()
    {
        _debugController.CompleteLastQuest();
    }

    private void RemoveRandomQuestButton()
    {
        _debugController.RemoveRandomQuest();
    }

    private void RemoveLastQuestButton()
    {
        _debugController.RemoveLastQuest();
    }
}
