using UnityEngine;

public class EnemyAttackEvents : MonoBehaviour
{
    [SerializeField] private int damage = 35;
    [SerializeField] private Health player;        // arrastras el Player aquí
    [SerializeField] private float hitRange = 2.5f;
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        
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
