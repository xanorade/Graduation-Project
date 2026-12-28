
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

    [Header("Checkpoint")]
    [SerializeField] private StoryStateSnapshot chaseStartSnapshot;

    [Header("Lighting")]
    [SerializeField] private HouseLightingController houseLighting;

    [Header("Debug")]
    [SerializeField] private bool hasTriggered;

    public void ForceSetTriggered()
    {
        hasTriggered = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (toiletInteractable == null ||
            !toiletInteractable.HasBeenUsed)
            return;

        if (SaveManager.Instance == null ||
            !SaveManager.Instance.HasFlag("chase_ready"))
            return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        hasTriggered = true;

        // Player references
        if (playerController == null)
        {
            playerController = player;
        }

        if (playerUI == null)
        {
            playerUI = player.GetComponent<PlayerUI>();
        }

        bool dialogueStarted = false;

        if (dialogueManager != null && bathroomExitSequence != null)
        {
            dialogueStarted = dialogueManager.PlayDialogue(
                bathroomExitSequence,
                null,
                OnDialogueComplete
            );

            Debug.Log(
                "Bathroom Exit Dialogue Started: " + dialogueStarted
            );
        }
        else
        {
            Debug.LogWarning(
                "BathroomExitTrigger: DialogueManager veya sequence eksik, fallback chase başlatılıyor.",
                this
            );
        }

        if (!dialogueStarted)
        {
            StartCoroutine(ActivateBossSequence());
        }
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

        if (chaseStartSnapshot != null)
        {
            StoryLaunchData.SetCheckpoint(chaseStartSnapshot);
        }

        if (houseLighting == null)
        {
            houseLighting = FindFirstObjectByType<HouseLightingController>();
        }

        houseLighting?.SetRedMode(true, withFlicker: true);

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
