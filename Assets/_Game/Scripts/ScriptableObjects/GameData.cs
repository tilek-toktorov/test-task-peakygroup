using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "ScriptableObjects/GameData", order = 1)]
public class GameData : ScriptableObject
{
    [SerializeField] private List<Quest> _quests;
    [SerializeField] private int _maxActiveQuests;

    public List<Quest> Quests { get { return _quests; } }
    public int MaxActiveQuests { get { return _maxActiveQuests; } }
}
