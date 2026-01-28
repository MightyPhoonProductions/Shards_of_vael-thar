using UnityEngine;
using System.Collections;

public class EnemyCombat : MonoBehaviour
{
    public float attackCooldown = 1.5f;

    private WeaponController weapon;
    private EnemyMovement movement;
    private DirectionalInput directionalInput;
    private bool canAttack = true;

    void Awake()
    {
        weapon = GetComponent<WeaponController>();
        movement = GetComponent<EnemyMovement>();
        directionalInput = GetComponent<DirectionalInput>();
    }

    public void TryAttack(Transform target)
    {
        if (!canAttack)
            return;

        Vector3 lookDir = target.position - transform.position;
        lookDir.y = 0;
        transform.rotation = Quaternion.LookRotation(lookDir);

        movement.Stop();
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        canAttack = false;

        // Choose random allowed swing
        SwingType swing = weapon.weapon.allowedSwings[
            Random.Range(0, weapon.weapon.allowedSwings.Length)
        ];

        directionalInput.SetAISwing(swing);

        weapon.TryAttack();

        yield return new WaitForSeconds(attackCooldown);

        directionalInput.ClearAIOverride();
        canAttack = true;
    }
}
