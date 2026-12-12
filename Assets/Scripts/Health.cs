using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private bool destroyOnDeath = false;
    [SerializeField] private float invulnerabilityTime = 0f;
    private float invulnerableUntil;
    private int currentHealth;
    private bool isDead = false;
    public float HealthPercent => (float)currentHealth / maxHealth;   // de 0 a 1, para el Fill Amount
    

    public event Action OnHit;
    public event Action OnDeath;
    public event Action OnHealthChanged;

    void Awake() // en lugar de Start, solo para la línea de currentHealth = maxHealth
    {
        currentHealth = maxHealth;
    }  
    [ContextMenu("Recibir 25 de daño")]
    public void TestDamage()
    {
        TakeDamage(25);
    }
    public void TakeDamage(int amount)
    {
        if (isDead) return;                       // si ya está muerto, ignorar el golpe
        if(Time.time < invulnerableUntil) return; 
        invulnerableUntil = Time.time + invulnerabilityTime;
        

        currentHealth -= amount;
        OnHealthChanged?.Invoke();
        Debug.Log(gameObject.name + " recibió " + amount + " de daño. Vida: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            OnHit?.Invoke();                               // avisar: "¡me golpearon!"
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log(gameObject.name + " murió");
        OnDeath?.Invoke();                                    // avisar: "¡morí!"

        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return; 
        currentHealth += amount;                                   // 1. sumar
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);  // 2. recortar el resultado
        OnHealthChanged?.Invoke();
        Debug.Log("Vida: " + currentHealth);
    }

         
}