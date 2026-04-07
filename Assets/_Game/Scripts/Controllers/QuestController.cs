using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#region serializables
[System.Serializable]
public class QuestEntry
{
    public Quest Quest;
    public bool IsCompleted;
}

[System.Serializable]
public class QuestList
{
    public List<QuestEntry> QuestEntries = new List<QuestEntry>();

    public void AddQuest(Quest quest)
    {
        if (quest != null && !QuestEntries.Any(e => e.Quest == quest))
        {
            QuestEntries.Add(new QuestEntry { Quest = quest, IsCompleted = false });
        }
    }

    public void MarkQuestAsCompleted(Quest quest)
    {
        var entry = QuestEntries.FirstOrDefault(e => e.Quest == quest);

        if (entry != null)
        {
            entry.IsCompleted = true;
        }
    }

    // if no argument is given, removing the last added quest in the list
    public void RemoveQuestFromList()
    {
        if (QuestEntries.Count < 1) return;
        var entry = QuestEntries.Last();

        if (entry != null)
        {
            QuestEntries.Remove(entry);
        }
    }
    public void RemoveQuestFromList(Quest quest)
    {
        QuestEntries.RemoveAll(e => e.Quest == quest);
    }

    public int CountActiveQuests()
    {
        return QuestEntries.Count(entry => !entry.IsCompleted);
    }
}
#endregion

public class QuestController : MonoBehaviour
{
    [SerializeField] private JournalGUI _journalGUI;

    [SerializeField] private GameData _gameData;

    private QuestList _questList = new QuestList();

    public void AcceptQuest(Quest quest)
    {
        if (_gameData == null) return;

        // do not accept new quests if the number of active quests is at max
        if (_questList.CountActiveQuests() >= _gameData.MaxActiveQuests)
        {
            Debug.Log("Cannot accept new quests. Complete your existing ones.");
            return;
        }

        _questList.AddQuest(quest);
        UpdateUGUI();
    }

    public void CompleteQuest(Quest quest)
    {
        _questList.MarkQuestAsCompleted(quest);
        UpdateUGUI();
    }

    private void Start()
    {
        Debug.Log("Max active quests: " + _gameData.MaxActiveQuests);
        Debug.Log("Total number of quests: " + _gameData.Quests.Count);

        UpdateUGUI();
    }

    private void UpdateUGUI()
    {
        if (_journalGUI == null) return;

        _journalGUI.UpdateView(_questList);
    }

    #region debug/demo methods
    // this method was not specified in the task
    // and is used to test the functionality of the system;
    // pretty slow
    public void AcceptRandomQuest()
    {
        var availableQuests = _gameData.Quests
        .Where(q => !_questList.QuestEntries.Any(entry => entry.Quest == q))
        .ToList();

        if (availableQuests.Count > 0)
        {
            int randomIndex = Random.Range(0, availableQuests.Count);
            Quest randomQuest = availableQuests[randomIndex];

            AcceptQuest(randomQuest);
        } else
        {
            Debug.Log("No available quests.");
        }
    }

    // this method is only for demonstrational/debug purposes
    // we probably wouldn't need the "complete last available quest" functionality in the final product
    public void CompleteLastQuest()
    {
        var activeQuests = _questList.QuestEntries.Where(entry => !entry.IsCompleted).ToList();

        if (activeQuests.Count < 1) return;

        var lastQuest = activeQuests.Last().Quest;

        CompleteQuest(lastQuest);
    }

    // this method was not specified in the task
    // and is used to test the functionality of the system
    public void CompleteRandomQuest()
    {
        var activeQuests = _questList.QuestEntries.Where(entry => !entry.IsCompleted).ToList();

        if (activeQuests.Count < 1) return;

        var randomQuest = activeQuests[Random.Range(0, activeQuests.Count)].Quest;

        CompleteQuest(randomQuest);
    }

    // these methods are only for demonstrational/debug purposes
    // they were not specified in the task, but could probably be useful for testing
    public void RemoveQuest(Quest quest)
    {
        _questList.RemoveQuestFromList(quest);
        UpdateUGUI();
    }

    public void RemoveLastQuest()
    {
        _questList.RemoveQuestFromList();
        UpdateUGUI();
    }

    public void RemoveRandomQuest()
    {
        if (_questList.QuestEntries.Count < 1) return;

        var randomQuest = _questList.QuestEntries[Random.Range(0, _questList.QuestEntries.Count)].Quest;

        RemoveQuest(randomQuest);
    }
    #endregion
}
