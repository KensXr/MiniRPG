using UnityEngine;
using UnityEngine.InputSystem;

public class NPC : MonoBehaviour
{
    [SerializeField] private DialogueData dialogue;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private GameObject interactPrompt;

    private bool playerInRange;
    private InputAction interactAction;

    void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
    }

    void Update()
    {
        // El aviso se ve solo si estás cerca Y el diálogo no está abierto
        interactPrompt.SetActive(playerInRange && !dialogueUI.IsOpen);

        // Empezar a hablar
        if (playerInRange && !dialogueUI.IsOpen && !dialogueUI.JustClosed && interactAction.WasPressedThisFrame())
        {
            dialogueUI.StartDialogue(dialogue);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;   // si no es el Player, salir
        playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;  // si no es el Player, salir
        playerInRange = false;
    }

    public void SetDialogue(DialogueData newDialogue)
{
    dialogue = newDialogue;
}
}