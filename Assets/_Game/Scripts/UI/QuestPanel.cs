using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestPanel : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descText;
    [SerializeField] private Toggle _toggle;

    public void Initialize(QuestEntry questEntry)
    {
        _image.sprite = questEntry.Quest.Icon;
        _nameText.text = questEntry.Quest.Name;
        _descText.text = questEntry.Quest.Description;

        if (questEntry.IsCompleted)
        {
            _nameText.color = Color.gray;
            _descText.color = Color.grey;
            _toggle.isOn = true;
        } 
        else
        {
            _nameText.color = Color.yellow;
            _toggle.isOn = false;
        }
    }
}
