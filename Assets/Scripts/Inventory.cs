using UnityEngine;
using System;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    private List<ItemData> items = new List<ItemData>();
    public List<ItemData> Items => items;

    public event Action OnInventoryChanged;          // igual que OnHit en Health
    private Health health;


    void Start()
    {
        health = GetComponent<Health>();
    }
    public void AddItem(ItemData item)
    {
        items.Add(item);                          // añadirlo a la lista
        Debug.Log("Recogiste: " + item.itemName);           // el nombre del ítem
        OnInventoryChanged?.Invoke();                                      // avisar: "el inventario cambió"
    }

    public void RemoveItem(ItemData item)
    {
        items.Remove(item);                                      // quitarlo de la lista
        OnInventoryChanged?.Invoke();                                       // avisar también
    }

    public void UseItem(ItemData item)
    {
        if (item.healAmount > 0)
        {
            health.Heal(item.healAmount);
            RemoveItem(item);
        }
    }
}