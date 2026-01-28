using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;

    public int baseDamage;
    public float swingSpeed;
    public float staminaCost;
    public float range;

    public SwingType[] allowedSwings;
}
