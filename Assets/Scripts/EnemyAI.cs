using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{

    private enum EnemyState { Patrol, Chase, Attack }

    [SerializeField] private EnemyState state = EnemyState.Patrol;
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] wayPoints;
    [SerializeField] private int nextWayPoint;
    private NavMeshAgent agent;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(wayPoints[nextWayPoint].position);
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position); 

        switch (state)
        {
            case EnemyState.Patrol:
                Patrol();
                if (distance <= detectionRange) { state = EnemyState.Chase; }
                break;

            case EnemyState.Chase:
                agent.SetDestination(player.position);                                     
                if (distance > detectionRange) { state = EnemyState.Patrol; }
                else if (distance <= attackRange) { state = EnemyState.Attack; }
                break;

            case EnemyState.Attack:
                Debug.Log("¡Te ataco!");
                if (distance > attackRange) { state = EnemyState.Chase; }
                break;
        }
    }

    private void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < agent.stoppingDistance + 0.5f)
        {
            nextWayPoint = (nextWayPoint + 1) % wayPoints.Length;
            agent.SetDestination(wayPoints[nextWayPoint].position);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
