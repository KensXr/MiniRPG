using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;       // arrastra el Player
    [SerializeField] private GameObject panel;          // arrastra InventoryPanel
    [SerializeField] private Transform slotsContainer;  // arrastra SlotsContainer
    [SerializeField] private GameObject slotPrefab;     // arrastra el prefab Slot (desde Project)
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Behaviour cameraInput;
    private InputAction inventoryAction;

    void Start()
    {
        inventoryAction = InputSystem.actions.FindAction("Inventory");
        inventory.OnInventoryChanged += Refresh;            // ¿qué método redibuja?
    }

    void Update()
    {
        if (inventoryAction.WasPressedThisFrame())                      
        {
            bool open = !panel.activeSelf;              // si estaba cerrado → abrir, y al revés

            panel.SetActive(open);                      // como lo tenías antes
            playerMovement.SetInputEnabled(!open);       // lo contrario de open
            cameraInput.enabled = !open;
            
            Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;  // ternario (chuleta)
            Refresh();
        }
    }

    private void Refresh()
    {
        // 1. borrar las casillas anteriores
        foreach (Transform child in slotsContainer)
        {
            Destroy(child.gameObject);                         // destruir el OBJETO del hijo, no solo su Transform
        }

        // 2. una casilla nueva por cada ítem
        foreach (ItemData item in inventory.Items)        // la propiedad de solo lectura
        {
            GameObject slot = Instantiate(slotPrefab, slotsContainer);
            slot.GetComponent<Image>().sprite = item.icon;  // ponerle su icono
            slot.GetComponent<Button>().onClick.AddListener(() => inventory.UseItem(item));
        }
    }
}