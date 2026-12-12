using UnityEngine;

public class DropOnDeath : MonoBehaviour
{
    [SerializeField] private GameObject itemDrop;
    private Health health;

    void Start()
    {
        health = GetComponent<Health>();
        health.OnDeath += DropItem;
    }

    void DropItem()
    {
        Instantiate(itemDrop, transform.position + Vector3.up * 0.05f, Quaternion.identity);
    }
}
