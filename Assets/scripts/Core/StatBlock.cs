using UnityEngine;

[System.Serializable]
public class StatBlock
{
    public int maxHealth;
    public int stamina;
    public int strength;
    public int agility;
    public int defense;

    public StatBlock Clone()
    {
        return (StatBlock)MemberwiseClone();
    }
}
