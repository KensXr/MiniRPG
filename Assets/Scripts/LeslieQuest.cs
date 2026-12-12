using UnityEngine;

public class LeslieQuest : MonoBehaviour
{
    [SerializeField] private NPC npc;
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private Inventory inventory;
    [SerializeField] private ItemData rewardItem;
    [SerializeField] private DialogueData reminderDialogue;

    private bool rewardGiven = false;

    void Start()
    {
        dialogueUI.OnDialogueEnded += HandleDialogueEnded;
    }

    private void HandleDialogueEnded()
    {
        if (rewardGiven) return;

        inventory.AddItem(rewardItem);
        npc.SetDialogue(reminderDialogue);
        rewardGiven = true;
    }
}