using UnityEngine;

public class EnemyAttackEvents : MonoBehaviour
{
    [SerializeField] private int damage = 15;
    private Health player;      
    [SerializeField] private float hitRange = 2.5f;
    void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Health>();

    }


    public void DealDamage()                           // el nombre que pusiste en el Animation Event
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);   // enemigo ↔ jugador

        if (player != null && distance <= hitRange)
        {
            player.TakeDamage(damage);
        }
    }

}
