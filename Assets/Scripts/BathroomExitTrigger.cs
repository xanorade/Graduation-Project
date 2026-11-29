
using System.Collections;
using UnityEngine;

public class BathroomExitTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ToiletInteractable toiletInteractable;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private DialogueSequence bathroomExitSequence;

    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerUI playerUI;

    [SerializeField] private GameObject bossObject;

    [Header("Boss Settings")]
    [SerializeField] private float bossActivationDelay = 0.25f;

    [Header("Debug")]
    [SerializeField] private bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (toiletInteractable == null ||
            !toiletInteractable.HasBeenUsed)
            return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        // Player references
        if (playerController == null)
        {
            playerController = player;
        }

        if (playerUI == null)
        {
            playerUI = player.GetComponent<PlayerUI>();
        }

        // Validate references
        if (dialogueManager == null)
        {
            Debug.LogError("DialogueManager atanmamis!", this);
            return;
        }

        if (bathroomExitSequence == null)
        {
            Debug.LogError(
                "BathroomExitSequence atanmamis!",
                this
            );
            return;
        }

        // Start dialogue
        bool dialogueStarted = dialogueManager.PlayDialogue(
            bathroomExitSequence,
            null,
            OnDialogueComplete
        );

        Debug.Log(
            "Bathroom Exit Dialogue Started: " + dialogueStarted
        );

        if (!dialogueStarted)
            return;

        hasTriggered = true;
    }

    private void OnDialogueComplete()
    {
        StartCoroutine(ActivateBossSequence());
    }

    private IEnumerator ActivateBossSequence()
    {
        yield return new WaitForSeconds(bossActivationDelay);

        if (playerController != null)
        {
            playerController.UnlockSprint();
        }

        if (playerUI != null)
        {
            playerUI.ShowStaminaUI();
        }

        if (bossObject != null)
        {
            bossObject.SetActive(true);

            Debug.Log("Boss activated! Chase started.");
        }
        else
        {
            Debug.LogError("Boss Object null!", this);
        }
    }
}
