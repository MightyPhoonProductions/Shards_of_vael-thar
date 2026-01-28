using UnityEngine;
using System.Collections;

public class WeaponController : MonoBehaviour
{
    public WeaponData weapon;
    public CharacterStats ownerStats;
    public DirectionalInput directionalInput;

    private PlayerMovement movement;
    private bool isAttacking;

    private BlockController block;


    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        block = GetComponent<BlockController>();

    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            TryAttack();
    }

    public void TryAttack()
    {
        if (isAttacking)
            return;

        SwingType swing = directionalInput.CurrentSwing;

        if (!System.Array.Exists(weapon.allowedSwings, s => s == swing))
            return;

        if (!ownerStats.ConsumeStamina(weapon.staminaCost))
            return;

        StartCoroutine(PerformAttack(swing));
    }

    IEnumerator PerformAttack(SwingType swing)
    {
        isAttacking = true;

        // Slow movement during attack
        if (movement != null)
            movement.SetCombatState(true);

        float windupTime = 1f / weapon.swingSpeed;
        yield return new WaitForSeconds(windupTime);

        PerformHitCheck(swing);

        // Restore movement
        if (movement != null)
            movement.SetCombatState(false);

        isAttacking = false;
    }

    void PerformHitCheck(SwingType swing)
    {
        RaycastHit hit;
        Vector3 origin = Camera.main.transform.position;
        Vector3 direction = Camera.main.transform.forward;

        if (Physics.Raycast(origin, direction, out hit, weapon.range))
        {
            Health health = hit.collider.GetComponent<Health>();
            if (health == null)
                return;

            // Check for blocking
            BlockController block = hit.collider.GetComponent<BlockController>();
            if (block != null && block.CanBlock(swing))
                return;

            int damage =
                weapon.baseDamage +
                ownerStats.currentStats.strength;

            health.TakeDamage(damage);
        }
    }


}
