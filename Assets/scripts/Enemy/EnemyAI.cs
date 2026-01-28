using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public enum AIState
    {
        Idle,
        Chase,
        Attack
    }

    [Header("State")]
    public AIState currentState = AIState.Idle;

    [Header("Target")]
    public Transform target;
    public float detectionRange = 15f;
    public float attackRange = 2.2f;

    private EnemyMovement movement;
    private EnemyCombat combat;
    private EnemyDefense defense;

    void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        combat = GetComponent<EnemyCombat>();
        defense = GetComponent<EnemyDefense>();
    }

    void Update()
    {
        if (target == null)
            return;

        float distance = Vector3.Distance(transform.position, target.position);

        switch (currentState)
        {
            case AIState.Idle:
                HandleIdle(distance);
                break;

            case AIState.Chase:
                HandleChase(distance);
                break;

            case AIState.Attack:
                HandleAttack(distance);
                break;
        }
    }

    void HandleIdle(float distance)
    {
        if (distance <= detectionRange)
            currentState = AIState.Chase;
    }

    void HandleChase(float distance)
    {
        if (distance > detectionRange)
        {
            movement.Stop();
            currentState = AIState.Idle;
            return;
        }

        if (distance <= attackRange)
        {
            movement.Stop();
            currentState = AIState.Attack;
            return;
        }

        movement.MoveToTarget(target);
    }

    void HandleAttack(float distance)
    {
        if (distance > attackRange)
        {
            currentState = AIState.Chase;
            return;
        }

        // Chance to block while fighting
        if (defense != null && Random.value < 0.2f)
        {
            SwingType randomBlock =
                (SwingType)Random.Range(0, System.Enum.GetValues(typeof(SwingType)).Length);

            defense.TryBlock(randomBlock);
        }

        combat.TryAttack(target);
    }
}
