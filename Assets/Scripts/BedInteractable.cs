using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class BedInteractable : MonoBehaviour
{
    [Header("Endings")]
    [SerializeField] private EndingData quietSleepEndingData;
    [SerializeField] private EndingData escapeEndingData;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 1.2f;
    [SerializeField] private CanvasGroup fadeCanvasGroup;

    private bool hasTriggered;

    public bool CanInteract => !hasTriggered && ResolveEndingData() != null;

    private EndingData ResolveEndingData()
    {
        if (SaveManager.Instance == null)
            return null;

        if (SaveManager.Instance.HasFlag("chase_ready"))
            return escapeEndingData;

        if (SaveManager.Instance.HasFlag("quiet_sleep_ready"))
            return quietSleepEndingData;

        return null;
    }

    public string GetPrompt()
    {
        if (hasTriggered || SaveManager.Instance == null)
            return string.Empty;

        if (SaveManager.Instance.HasFlag("chase_ready") ||
            SaveManager.Instance.HasFlag("quiet_sleep_ready"))
        {
            return "E - Go to Sleep";
        }

        return string.Empty;
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (hasTriggered)
            return;

        EndingData selectedEnding = ResolveEndingData();
        if (selectedEnding == null)
            return;

        hasTriggered = true;

        DialogueManager dialogueManager =
            FindFirstObjectByType<DialogueManager>();
        if (dialogueManager != null && dialogueManager.IsPlaying)
        {
            dialogueManager.CancelCurrentDialogue();
        }

        PlayerController playerController =
            FindFirstObjectByType<PlayerController>();
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        PlayerInteractor targetInteractor = interactor != null
            ? interactor
            : FindFirstObjectByType<PlayerInteractor>();
        if (targetInteractor != null)
        {
            targetInteractor.SetInteractionLocked(true);
            targetInteractor.enabled = false;
        }

        PlayerHiding playerHiding =
            FindFirstObjectByType<PlayerHiding>();
        if (playerHiding != null)
        {
            playerHiding.enabled = false;
        }

        MomChase momChase = FindFirstObjectByType<MomChase>(
            FindObjectsInactive.Exclude
        );
        if (momChase != null && momChase.gameObject.activeInHierarchy)
        {
            NavMeshAgent agent = momChase.GetComponent<NavMeshAgent>();
            if (agent != null && agent.isOnNavMesh)
            {
                agent.ResetPath();
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
            }

            momChase.enabled = false;
        }

        MomTouchDeath[] touchDeaths = FindObjectsByType<MomTouchDeath>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        );
        foreach (MomTouchDeath touchDeath in touchDeaths)
        {
            touchDeath.enabled = false;
        }

        StartCoroutine(SleepEndingSequence(selectedEnding));
    }

    private IEnumerator SleepEndingSequence(EndingData selectedEnding)
    {
        GameObject tempOverlay = null;
        CanvasGroup targetCanvasGroup = fadeCanvasGroup;

        if (targetCanvasGroup == null)
        {
            tempOverlay = CreateTempFadeOverlay(out targetCanvasGroup);
        }

        if (targetCanvasGroup != null)
        {
            targetCanvasGroup.gameObject.SetActive(true);
            targetCanvasGroup.alpha = 0f;
            targetCanvasGroup.blocksRaycasts = true;

            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = fadeDuration <= 0f
                    ? 1f
                    : Mathf.Clamp01(elapsed / fadeDuration);
                targetCanvasGroup.alpha = t;
                yield return null;
            }

            targetCanvasGroup.alpha = 1f;
            targetCanvasGroup.blocksRaycasts = false;
        }
        else
        {
            yield return new WaitForSecondsRealtime(fadeDuration);
        }

        EndingManager endingManager = EndingManager.Instance;
        if (endingManager == null)
        {
            endingManager = FindFirstObjectByType<EndingManager>();
        }

        if (endingManager != null)
        {
            endingManager.CompleteEnding(selectedEnding);
        }
        else
        {
            Debug.LogError("BedInteractable: EndingManager bulunamadı!", this);
        }

        if (tempOverlay != null)
        {
            Destroy(tempOverlay);
        }
    }

    private GameObject CreateTempFadeOverlay(out CanvasGroup group)
    {
        GameObject overlayGo = new GameObject(
            "TempBedFadeOverlay",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasGroup)
        );
        Canvas canvas = overlayGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        group = overlayGo.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = true;

        GameObject imageGo = new GameObject(
            "BlackImage",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );
        imageGo.transform.SetParent(overlayGo.transform, false);

        RectTransform rect = imageGo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image img = imageGo.GetComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = true;

        return overlayGo;
    }
}
