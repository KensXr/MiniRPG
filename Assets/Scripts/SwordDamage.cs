using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    [SerializeField] private int damage = 25;

    // Unity llama a este método solo cuando algo entra en el trigger
    private void OnTriggerEnter(Collider other)
    {
        // Buscar el componente Health en lo que tocamos
        Health health = other.GetComponent<Health>();

        // Si lo tiene (no todo tiene vida: el suelo, los cubos...)
        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
}