using UnityEngine;

public class AttackEvents : MonoBehaviour
{
    // El collider de la espada (lo arrastras en el Inspector)
    [SerializeField] private Collider swordCollider;

    void Start()
    {
        // Al empezar, la espada NO hace daño
        swordCollider.enabled = false;
    }

    // La animación llamará a este método cuando empiece el tajo
    public void EnableSword()
    {
        swordCollider.enabled = true;
    }

    // ...y a este cuando termine
    public void DisableSword()
    {
        swordCollider.enabled = false;
    }
}