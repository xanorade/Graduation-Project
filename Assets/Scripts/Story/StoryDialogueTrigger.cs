
using UnityEngine;

public class StoryDialogueTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private PlayerController playerController;

    [Header("Dialogue Sequences")]
    [SerializeField] private DialogueSequence dollsDialogue;
    [SerializeField] private DialogueSequence noDollsDialogue;

    [Header("Trigger Settings")]
    [SerializeField] private string triggerID = "toilet_dolls_dialogue";

    private bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        PlayerController enteringPlayer =
            other.GetComponentInParent<PlayerController>();

        if (enteringPlayer == null || enteringPlayer != playerController)
            return;

        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager bulunamadı!", this);
            return;
        }

        if (StoryInventory.Instance == null)
        {
            Debug.LogError("StoryInventory bulunamadı!", this);
            return;
        }

        if (dialogueManager == null)
        {
            Debug.LogError("DialogueManager atanmamış!", this);
            return;
        }

        string flagID = "trigger_" + triggerID;

        if (SaveManager.Instance.HasFlag(flagID))
        {
            hasTriggered = true;
            return;
        }

        DialogueSequence selectedDialogue =
            StoryInventory.Instance.HasItem("dolls")
                ? dollsDialogue
                : noDollsDialogue;

        if (selectedDialogue == null)
        {
            Debug.LogError("Dialogue sequence is missing!", this);
            return;
        }

        hasTriggered = true;

        SaveManager.Instance.SetFlag(flagID);
        SaveManager.Instance.DiscoverNode("decision_dolls");

        if (StoryInventory.Instance.HasItem("dolls"))
        {
            SaveManager.Instance.SetChoice("take_dolls");
            SaveManager.Instance.DiscoverNode("route_dolls");
        }
        else
        {
            SaveManager.Instance.SetChoice("leave_dolls");
            SaveManager.Instance.DiscoverNode("route_no_dolls");
        }

        dialogueManager.PlayDialogue(
            selectedDialogue,
            transform
        );
    }
}
