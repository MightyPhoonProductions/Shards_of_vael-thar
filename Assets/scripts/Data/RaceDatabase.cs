using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/Race Database")]
public class RaceDatabase : ScriptableObject
{
    public List<RaceEntry> races;
}

[System.Serializable]
public class RaceEntry
{
    public RaceType race;
    public StatBlock baseStats;
}
