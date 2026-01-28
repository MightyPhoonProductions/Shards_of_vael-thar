using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public RaceType race;
    public RaceDatabase raceDatabase;

    public StatBlock currentStats;
    public int currentHealth;
    public int currentStamina;

    public float staminaRegenRate = 15f;

    void Awake()
    {
        InitializeStats();
    }

    void InitializeStats()
    {
        foreach (var entry in raceDatabase.races)
        {
            if (entry.race == race)
            {
                currentStats = entry.baseStats.Clone();
                currentHealth = currentStats.maxHealth;
                currentStamina = currentStats.stamina;
                return;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        int finalDamage = Mathf.Max(damage - currentStats.defense, 1);
        currentHealth -= finalDamage;
    }

    public bool ConsumeStamina(float amount)
    {
        if (currentStamina < amount)
            return false;

        currentStamina -= Mathf.RoundToInt(amount);
        return true;
    }

    void Update()
    {
        if (currentStamina < currentStats.stamina)
        {
            currentStamina += Mathf.RoundToInt(staminaRegenRate * Time.deltaTime);
            currentStamina = Mathf.Min(currentStamina, currentStats.stamina);
        }
    }
}
