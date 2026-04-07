using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugController : MonoBehaviour
{
    [SerializeField] private QuestController _questController;

    public void AddRandomQuest()
    {
        _questController.AcceptRandomQuest();
    }

    public void CompleteRandomQuest()
    {
        _questController.CompleteRandomQuest();
    }

    public void CompleteLastQuest()
    {
        _questController.CompleteLastQuest();
    }

    public void RemoveRandomQuest()
    {
        _questController.RemoveRandomQuest();
    }

    public void RemoveLastQuest()
    {
        _questController.RemoveLastQuest();
    }
}
