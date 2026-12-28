
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ToiletInteractable : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInteractor playerInteractor;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private CanvasGroup blackoutCanvasGroup;

    [Header("Dialogue")]
    [SerializeField] private DialogueSequence afterUseSequence;

    [Header("Toilet Settings")]
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float blackoutDuration = 5f;

    [Header("Events")]
    [SerializeField] private UnityEvent onToiletUsed;

    [Header("Story References")]
    [SerializeField] private DoorInteractable bathroomDoor;
    [SerializeField] private BathroomMirrorDecision mirrorDecision;
    [SerializeField] private BathroomSinkInteractable bathroomSink;

    [Header("Audio")]
    [SerializeField] private AudioSource flushAudioSource;
    [SerializeField] private AudioClip toiletFlushClip;
    [SerializeField] private float flushVolume = 0.8f;
    [SerializeField] private float flushDelayInBlackout = 2.5f;

    private bool isUsing;
    private bool hasBeenUsed;
    private bool previousControllerState;

    public bool CanInteract => !isUsing && !hasBeenUsed;
    public bool HasBeenUsed => hasBeenUsed;

    public void ForceSetUsed()
    {
        hasBeenUsed = true;
        isUsing = false;
    }

    private void Awake()
    {
        if (blackoutCanvasGroup != null)
        {
            blackoutCanvasGroup.alpha = 0f;
            blackoutCanvasGroup.interactable = false;
            blackoutCanvasGroup.blocksRaycasts = false;
        }
    }

    public string GetPrompt()
    {
        return "E - Use";
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (!CanInteract)
            return;

        if (playerInteractor == null)
            playerInteractor = interactor;

        if (playerController == null ||
            playerInteractor == null ||
            blackoutCanvasGroup == null ||
            dialogueManager == null ||
            afterUseSequence == null)
        {
            Debug.LogError(
                "ToiletInteractable references are missing!",
                this
            );
            return;
        }

        StartCoroutine(UseToilet());
    }

    private IEnumerator UseToilet()
    {
        isUsing = true;

        // Save and disable player movement.
        previousControllerState = playerController.enabled;
        playerController.enabled = false;

        // Lock other interactions.
        playerInteractor.SetInteractionLocked(true);

        // Start blackout.
        blackoutCanvasGroup.gameObject.SetActive(true);
        blackoutCanvasGroup.blocksRaycasts = true;

        yield return FadeScreen(0f, 1f);

        bool hasDolls = StoryInventory.Instance != null &&
                        StoryInventory.Instance.HasItem("dolls");

        if (hasDolls)
        {
            if (bathroomDoor != null)
                bathroomDoor.ForceCloseAndLock();
        }
        else if (SaveManager.Instance != null)
        {
            SaveManager.Instance.DiscoverNode("decision_dolls");
            SaveManager.Instance.DiscoverNode("route_no_dolls");
            SaveManager.Instance.SetChoice("leave_dolls");
            SaveManager.Instance.SetFlag("quiet_sleep_ready");
        }

        // Toilet usage duration (play flush sound inside blackout without altering total duration).
        float clampedFlushDelay = Mathf.Clamp(flushDelayInBlackout, 0f, blackoutDuration);
        if (clampedFlushDelay > 0f)
            yield return new WaitForSecondsRealtime(clampedFlushDelay);

        if (flushAudioSource != null && toiletFlushClip != null)
            flushAudioSource.PlayOneShot(toiletFlushClip, flushVolume);

        float remainingBlackout = Mathf.Max(0f, blackoutDuration - clampedFlushDelay);
        if (remainingBlackout > 0f)
            yield return new WaitForSecondsRealtime(remainingBlackout);

        hasBeenUsed = true;

        onToiletUsed?.Invoke();

        // Restore screen.
        yield return FadeScreen(1f, 0f);

        blackoutCanvasGroup.blocksRaycasts = false;
        isUsing = false;

        if (hasDolls && bathroomSink == null && mirrorDecision != null)
        {
            mirrorDecision.BeginDecision();
            yield break;
        }

        if (hasDolls && bathroomSink == null && mirrorDecision == null)
        {
            Debug.LogError(
                "ToiletInteractable: bathroomSink ve mirrorDecision atanmamış! Softlock önleniyor.",
                this
            );

            if (bathroomDoor != null)
                bathroomDoor.SetCanOpen(true);
        }

        // Restore player movement.
        playerController.enabled = previousControllerState;

        playerInteractor.SetInteractionLocked(false);

        if (bathroomSink != null)
            bathroomSink.EnableWash();

        if (!hasDolls)
        {
            // Start dialogue through DialogueManager.
            bool dialogueStarted = dialogueManager.PlayDialogue(
                afterUseSequence
            );

            Debug.Log(
                "After Toilet Dialogue Started: " + dialogueStarted
            );
        }
    }

    private IEnumerator FadeScreen(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        blackoutCanvasGroup.alpha = startAlpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = fadeDuration <= 0f
                ? 1f
                : Mathf.Clamp01(elapsed / fadeDuration);

            blackoutCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                t
            );

            yield return null;
        }

        blackoutCanvasGroup.alpha = endAlpha;
    }
}
