using Unity.VisualScripting;
using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    [SerializeField] private int damage = 25;
    [SerializeField] private int specialDamage = 50;
    private Animator animator;



    void Start()
    {
        animator = GetComponentInParent<Animator>();
    }


    // Unity llama a este método solo cuando algo entra en el trigger
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) return;
        // Buscar el componente Health en lo que tocamos
        Health health = other.GetComponent<Health>();
        bool isSpecialAttack = animator.GetCurrentAnimatorStateInfo(0).IsName("SpecialAttack");

        // Si lo tiene (no todo tiene vida: el suelo, los cubos...)
        if (health != null && isSpecialAttack)
        {
            health.TakeDamage(specialDamage);
        }
        else if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
}