using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{

    private enum EnemyState { Patrol, Chase, Attack }

    [SerializeField] private EnemyState state = EnemyState.Patrol;
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float attackRange = 2f;
    private Transform player;
    [SerializeField] private Transform[] wayPoints;
    [SerializeField] private int nextWayPoint;
    private NavMeshAgent agent;
    private Animator animator;
    [SerializeField] private float attackCooldown = 1.5f;
    private float nextAttackTime = 0f;
    private Health health;
    private Health playerHealth;
    private bool playerDead;
    [SerializeField] private float hitStunCooldown = 2f;
    private float hitStunUntil;
    [SerializeField] private float waitTime = 2f;
    private bool isWaiting;
    private float nextWalk;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(wayPoints[nextWayPoint].position);
        animator = GetComponentInChildren<Animator>();

        health = GetComponent<Health>();
        health.OnHit += HandleHit;
        health.OnDeath += HandleDeath;
        player = GameObject.FindWithTag("Player").transform;
        playerHealth = player.GetComponent<Health>();
        playerHealth.OnDeath += HandlePlayerDeath;

    }

    void Update()
    {
        agent.isStopped = animator.GetCurrentAnimatorStateInfo(0).IsName("Hit") || animator.GetCurrentAnimatorStateInfo(0).IsName("Attack");
        animator.SetFloat("Speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);

        float distance = Vector3.Distance(transform.position, player.position);

        if (playerDead)
        {
            Patrol();
            return;
        }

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
                if (Time.time >= nextAttackTime)
                {
                    animator.SetTrigger("Attack");
                    nextAttackTime = Time.time + attackCooldown;
                }
                if (distance > attackRange) { state = EnemyState.Chase; }
                break;
        }
    }

    private void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < agent.stoppingDistance + 0.5f)
        {
            if (!isWaiting)
            {
                // Acaba de llegar: empieza a esperar
                isWaiting = true;
                nextWalk = Time.time + waitTime;                  // hasta cuándo espera
            }
            else if (Time.time >= nextWalk)                      // ¿ya terminó la espera?
            {
                // Terminó de esperar: al siguiente waypoint
                isWaiting = false;
                nextWayPoint = (nextWayPoint + 1) % wayPoints.Length;
                agent.SetDestination(wayPoints[nextWayPoint].position);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    private void HandleHit()
    {
        if (Time.time < hitStunUntil) return;
        animator.SetTrigger("Hit");            // reproducir la animación Hit
        hitStunUntil = Time.time + hitStunCooldown;
    }

    private void HandleDeath()
    {
        animator.SetTrigger("Die");            // reproducir la animación Die
        agent.isStopped = true;          // que deje de moverse
        GetComponent<Collider>().enabled = false;   // que tu espada ya no lo golpee (ni lo empuje)
        enabled = false;                     // apagar este script
    }

    private void HandlePlayerDeath()
    {
        playerDead = true;
    }
}
