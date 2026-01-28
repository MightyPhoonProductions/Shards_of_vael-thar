using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void MoveToTarget(Transform target)
    {
        agent.isStopped = false;
        agent.SetDestination(target.position);
    }

    public void Stop()
    {
        agent.isStopped = true;
    }
}
