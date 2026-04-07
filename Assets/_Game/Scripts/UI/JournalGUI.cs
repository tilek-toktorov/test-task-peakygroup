using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class JournalGUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _questListEmptyText;
    [SerializeField] private Transform _questPanelsParent;

    [SerializeField] private GameObject _questPanelPrefab;

    public void UpdateView(QuestList questList)
    {
        foreach (Transform child in _questPanelsParent)
        {
            Destroy(child.gameObject);
        }

        if (questList.QuestEntries.Count < 1)
        {
            _questListEmptyText.gameObject.SetActive(true);

            return;
        }

        _questListEmptyText.gameObject.SetActive(false);

        // we sort the entries so the active quests would be at the beginning of the list
        var sortedEntries = 
            questList.QuestEntries.OrderBy(e => e.IsCompleted);

        foreach (QuestEntry questEntry in sortedEntries)
        {
            GameObject go = Instantiate(_questPanelPrefab, _questPanelsParent);
            go.GetComponent<QuestPanel>().Initialize(questEntry);
        }
    }
}
