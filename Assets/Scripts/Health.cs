using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    void Start()
    {
        // Al empezar, la vida actual es la máxima
        currentHealth = maxHealth;
    }
    [ContextMenu("Recibir 25 de daño")]
    public void TestDamage()
    {
        TakeDamage(25);
    }
    public void TakeDamage(int amount)
    {
        // Restar el daño a la vida actual
        currentHealth -= amount;
        Debug.Log(gameObject.name + " recibió " + amount + " de daño. Vida: " + currentHealth);

        // Si la vida llega a 0 o menos, morir
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " murió");
        Destroy(gameObject);
    }
}