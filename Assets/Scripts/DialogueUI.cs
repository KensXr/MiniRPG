using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI lineText;
    [SerializeField] private PlayerMovement playerMovement;

    public event Action OnDialogueEnded;
    public bool IsOpen => panel.activeSelf;

    private DialogueData current;
    private int index;
    private int openedFrame;
    private InputAction interactAction;
    private int closedFrame;
    public bool JustClosed => Time.frameCount == closedFrame;

    void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
    }

    public void StartDialogue(DialogueData dialogue)
    {
        current = dialogue;
        index = 0;
        openedFrame = Time.frameCount;

        nameText.text = current.speakerName;
        lineText.text = current.lines[index];     // la primera frase
        panel.SetActive(true);
        playerMovement.SetInputEnabled(false);

    }

    void Update()
    {
        if (!IsOpen) return;
        if (Time.frameCount == openedFrame) return;   // ignora la E que abrió el diálogo

        if (interactAction.WasPressedThisFrame())
        {
            index++;
            if (index >= current.lines.Length)                 // ¿ya no quedan frases?
            {
                EndDialogue();
            }
            else
            {
                lineText.text = current.lines[index]; 
            }
        }
    }

    private void EndDialogue()
    {
        panel.SetActive(false);
        playerMovement.SetInputEnabled(true);
        OnDialogueEnded?.Invoke();
        closedFrame = Time.frameCount;
        
    }
}