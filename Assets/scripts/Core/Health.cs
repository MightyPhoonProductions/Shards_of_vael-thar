using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public bool isDead { get; private set; }

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDead)
            return;

        currentHealth -= amount;

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;

        // Disable movement
        if (TryGetComponent(out PlayerMovement playerMove))
            playerMove.enabled = false;

        if (TryGetComponent(out EnemyMovement enemyMove))
            enemyMove.enabled = false;

        // Disable AI
        if (TryGetComponent(out EnemyAI enemyAI))
            enemyAI.enabled = false;

        // Disable combat
        if (TryGetComponent(out WeaponController weapon))
            weapon.enabled = false;

        if (TryGetComponent(out BlockController block))
            block.enabled = false;

        // Enemy dies → destroy
        if (CompareTag("Enemy"))
        {
            Destroy(gameObject, 1.5f);
        }
        else
        {
            // Player dies
            Debug.Log("PLAYER DIED");
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
