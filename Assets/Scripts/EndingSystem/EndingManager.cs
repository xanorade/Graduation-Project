using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance { get; private set; }

    [Header("Scene Settings")]
    [SerializeField] private string titleSceneName = "title screen";

    [Header("Ending UI")]
    [SerializeField] private GameObject endingScreenPanel;
    [SerializeField] private TMP_Text endingTitleText;
    [SerializeField] private TMP_Text endingDescriptionText;
    [SerializeField] private Button returnToMenuButton;
    [SerializeField] private CanvasGroup returnButtonCanvasGroup;

    [Header("Sequence Timing")]
    [SerializeField] private float titleFadeDuration = 1.0f;
    [SerializeField] private float postTitleDelay = 0.35f;
    [SerializeField] private float typewriterCharDelay = 0.03f;
    [SerializeField] private float postTypewriterDelay = 0.3f;
    [SerializeField] private float buttonFadeDuration = 0.6f;

    [Header("Ending Music")]
    [SerializeField] private AudioSource endingMusicSource;
    [SerializeField] private float musicFadeInDuration = 1.0f;
    [SerializeField] private float otherAudioFadeOutDuration = 0.6f;

    [Header("Testing")]
    [SerializeField] private EndingData testEnding;

    private bool endingCompleted;
    private bool canReturnToTitle;
    private bool isReturningToTitle;
    private Coroutine musicFadeRoutine;

    public bool IsEndingActive => endingCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (endingScreenPanel != null)
            endingScreenPanel.SetActive(false);

        if (returnButtonCanvasGroup == null && returnToMenuButton != null)
            returnButtonCanvasGroup = returnToMenuButton.GetComponent<CanvasGroup>();

        if (returnToMenuButton != null &&
            returnToMenuButton.onClick.GetPersistentEventCount() == 0)
        {
            returnToMenuButton.onClick.AddListener(ReturnToTitle);
        }

        if (endingMusicSource == null)
            endingMusicSource = GetComponent<AudioSource>();

        if (endingMusicSource != null)
        {
            endingMusicSource.playOnAwake = false;
            endingMusicSource.spatialBlend = 0f;
            endingMusicSource.ignoreListenerPause = true;
        }
    }

    private void Update()
    {
        if (!canReturnToTitle || isReturningToTitle || Keyboard.current == null)
            return;

        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            ReturnToTitle();
        }
    }

    public void CompleteEnding(EndingData endingData)
    {
        if (endingCompleted)
            return;

        if (endingData == null)
        {
            Debug.LogError("EndingData bulunamadı!");
            return;
        }

        if (string.IsNullOrEmpty(endingData.EndingID))
        {
            Debug.LogError("Ending ID boş olamaz!");
            return;
        }

        endingCompleted = true;

        SaveManager saveManager = SaveManager.Instance;
        if (saveManager != null)
        {
            saveManager.UnlockEnding(endingData.EndingID);
            saveManager.DiscoverNode(endingData.EndingID);
            saveManager.CompleteRun();
        }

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

        PlayerInteractor playerInteractor =
            FindFirstObjectByType<PlayerInteractor>();
        if (playerInteractor != null)
        {
            playerInteractor.SetInteractionLocked(true);
            playerInteractor.enabled = false;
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

            MomTouchDeath[] touchDeaths =
                momChase.GetComponentsInChildren<MomTouchDeath>(false);
            foreach (MomTouchDeath touchDeath in touchDeaths)
            {
                touchDeath.enabled = false;
            }
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log(
            "Ending completed: " + endingData.EndingName
        );

        StartCoroutine(FadeOutOtherAudioSources());

        if (endingData.endingMusic != null && endingMusicSource != null)
        {
            if (musicFadeRoutine != null)
                StopCoroutine(musicFadeRoutine);
            musicFadeRoutine = StartCoroutine(PlayEndingMusicRoutine(endingData));
        }

        if (endingScreenPanel != null)
        {
            StartCoroutine(PlayEndingSequence(endingData));
        }
        else
        {
            ReturnToTitle();
        }
    }

    private IEnumerator PlayEndingSequence(EndingData endingData)
    {
        canReturnToTitle = false;

        if (returnButtonCanvasGroup == null && returnToMenuButton != null)
            returnButtonCanvasGroup = returnToMenuButton.GetComponent<CanvasGroup>();

        if (endingTitleText != null)
        {
            endingTitleText.text = endingData.EndingName;
            Color c = endingTitleText.color;
            c.a = 0f;
            endingTitleText.color = c;
        }

        if (endingDescriptionText != null)
        {
            endingDescriptionText.text = endingData.Description;
            endingDescriptionText.maxVisibleCharacters = 0;
        }

        if (returnButtonCanvasGroup != null)
        {
            returnButtonCanvasGroup.alpha = 0f;
            returnButtonCanvasGroup.interactable = false;
            returnButtonCanvasGroup.blocksRaycasts = false;
        }

        if (returnToMenuButton != null)
            returnToMenuButton.interactable = false;

        endingScreenPanel.SetActive(true);

        // 1. Title fade-in
        if (endingTitleText != null)
        {
            Color titleColor = endingTitleText.color;
            float elapsed = 0f;
            while (elapsed < titleFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                titleColor.a = titleFadeDuration <= 0f
                    ? 1f
                    : Mathf.Clamp01(elapsed / titleFadeDuration);
                endingTitleText.color = titleColor;
                yield return null;
            }

            titleColor.a = 1f;
            endingTitleText.color = titleColor;
        }

        // 2. Pause after title
        if (postTitleDelay > 0f)
            yield return new WaitForSecondsRealtime(postTitleDelay);

        // 3. Typewriter effect on description (skip with Left Click or Space)
        if (endingDescriptionText != null)
        {
            endingDescriptionText.ForceMeshUpdate();
            int totalChars = endingDescriptionText.textInfo.characterCount;
            int visibleChars = 0;
            float charTimer = 0f;

            endingDescriptionText.maxVisibleCharacters = 0;

            while (visibleChars < totalChars)
            {
                if (WasSkipPressed())
                {
                    visibleChars = totalChars;
                    endingDescriptionText.maxVisibleCharacters = totalChars;
                    break;
                }

                if (typewriterCharDelay <= 0f)
                {
                    visibleChars = totalChars;
                    endingDescriptionText.maxVisibleCharacters = totalChars;
                    break;
                }

                charTimer += Time.unscaledDeltaTime;
                while (charTimer >= typewriterCharDelay && visibleChars < totalChars)
                {
                    charTimer -= typewriterCharDelay;
                    visibleChars++;
                }

                endingDescriptionText.maxVisibleCharacters = visibleChars;
                yield return null;
            }

            endingDescriptionText.maxVisibleCharacters = totalChars;
        }

        // 4. Short breath before button
        if (postTypewriterDelay > 0f)
            yield return new WaitForSecondsRealtime(postTypewriterDelay);

        // 5. Button fade-in & activation
        if (returnButtonCanvasGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < buttonFadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                returnButtonCanvasGroup.alpha = buttonFadeDuration <= 0f
                    ? 1f
                    : Mathf.Clamp01(elapsed / buttonFadeDuration);
                yield return null;
            }

            returnButtonCanvasGroup.alpha = 1f;
            returnButtonCanvasGroup.interactable = true;
            returnButtonCanvasGroup.blocksRaycasts = true;
        }

        if (returnToMenuButton != null)
            returnToMenuButton.interactable = true;

        canReturnToTitle = true;
    }

    private bool WasSkipPressed()
    {
        bool leftClick = Mouse.current != null &&
                         Mouse.current.leftButton.wasPressedThisFrame;
        bool spacePressed = Keyboard.current != null &&
                            Keyboard.current.spaceKey.wasPressedThisFrame;
        return leftClick || spacePressed;
    }

    private IEnumerator FadeOutOtherAudioSources()
    {
        AudioSource[] allSources = FindObjectsByType<AudioSource>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        );

        var targets = new System.Collections.Generic.List<(AudioSource source, float startVol)>();
        foreach (AudioSource src in allSources)
        {
            if (src == null || src == endingMusicSource)
                continue;

            if (src.isPlaying)
                targets.Add((src, src.volume));
        }

        if (targets.Count == 0)
            yield break;

        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.01f, otherAudioFadeOutDuration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / safeDuration);

            foreach (var entry in targets)
            {
                if (entry.source != null)
                    entry.source.volume = Mathf.Lerp(entry.startVol, 0f, t);
            }

            yield return null;
        }

        foreach (var entry in targets)
        {
            if (entry.source != null)
            {
                entry.source.volume = 0f;
                entry.source.Stop();
            }
        }
    }

    private IEnumerator PlayEndingMusicRoutine(EndingData endingData)
    {
        endingMusicSource.Stop();
        endingMusicSource.clip = endingData.endingMusic;
        endingMusicSource.loop = endingData.loopMusic;
        endingMusicSource.volume = 0f;
        endingMusicSource.Play();

        float targetVol = Mathf.Clamp01(endingData.musicVolume);
        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.01f, musicFadeInDuration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / safeDuration);
            endingMusicSource.volume = Mathf.Lerp(0f, targetVol, t);
            yield return null;
        }

        endingMusicSource.volume = targetVol;
        musicFadeRoutine = null;
    }

    private void StopEndingMusic()
    {
        if (musicFadeRoutine != null)
        {
            StopCoroutine(musicFadeRoutine);
            musicFadeRoutine = null;
        }

        if (endingMusicSource != null)
            endingMusicSource.Stop();
    }

    public void ReturnToTitle()
    {
        if (isReturningToTitle)
            return;

        isReturningToTitle = true;
        StopEndingMusic();
        StoryLaunchData.ClearAll();
        SceneManager.LoadScene(titleSceneName);
    }

    private void OnDestroy()
    {
        StopEndingMusic();
    }

    public void TestEnding()
    {
        CompleteEnding(testEnding);
    }
}
