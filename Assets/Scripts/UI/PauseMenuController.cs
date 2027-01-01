using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Minimal black-screen pause menu (ESC). Styled to match the Ending screen.
/// Works while Time.timeScale == 0 (all timing uses unscaled/realtime).
/// </summary>
public class PauseMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string titleSceneName = "title screen";

    [Header("UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private TMP_Text pauseTitleText;
    [SerializeField] private Button backToMenuButton;
    [SerializeField] private TMP_Text backToMenuText;
    [SerializeField] private Button resumeButton;
    [SerializeField] private TMP_Text resumeText;

    [Header("Typewriter")]
    [SerializeField] private float typewriterCharDelay = 0.03f;
    [SerializeField] private float delayBetweenLines = 0.12f;

    private bool isPaused;
    private bool isLeaving;
    private Coroutine typewriterRoutine;

    private PlayerController cachedPlayer;
    private PlayerInteractor cachedInteractor;
    private bool prevPlayerEnabled;
    private bool prevInteractorEnabled;
    private CursorLockMode prevLockState;
    private bool prevCursorVisible;

    private string titleFull, backFull, resumeFull;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        titleFull = pauseTitleText != null ? pauseTitleText.text : string.Empty;
        backFull = backToMenuText != null ? backToMenuText.text : string.Empty;
        resumeFull = resumeText != null ? resumeText.text : string.Empty;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (backToMenuButton != null)
            backToMenuButton.onClick.AddListener(BackToMainMenu);
        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);
    }

    private void Update()
    {
        if (isLeaving || Keyboard.current == null)
            return;

        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (isPaused)
        {
            Resume();
            return;
        }

        if (EndingManager.Instance != null && EndingManager.Instance.IsEndingActive)
            return;

        Pause();
    }

    public void Pause()
    {
        if (isPaused || isLeaving)
            return;

        isPaused = true;

        prevLockState = Cursor.lockState;
        prevCursorVisible = Cursor.visible;

        cachedPlayer = FindFirstObjectByType<PlayerController>();
        prevPlayerEnabled = cachedPlayer != null && cachedPlayer.enabled;
        if (cachedPlayer != null)
            cachedPlayer.enabled = false;

        cachedInteractor = FindFirstObjectByType<PlayerInteractor>();
        prevInteractorEnabled = cachedInteractor != null && cachedInteractor.enabled;
        if (cachedInteractor != null)
            cachedInteractor.enabled = false;

        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        if (typewriterRoutine != null)
            StopCoroutine(typewriterRoutine);
        typewriterRoutine = StartCoroutine(TypewriterSequence());
    }

    public void Resume()
    {
        if (!isPaused)
            return;

        isPaused = false;

        if (typewriterRoutine != null)
        {
            StopCoroutine(typewriterRoutine);
            typewriterRoutine = null;
        }

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (cachedPlayer != null)
            cachedPlayer.enabled = prevPlayerEnabled;
        if (cachedInteractor != null)
            cachedInteractor.enabled = prevInteractorEnabled;

        Cursor.lockState = prevLockState;
        Cursor.visible = prevCursorVisible;
    }

    public void BackToMainMenu()
    {
        if (isLeaving)
            return;

        isLeaving = true;

        if (typewriterRoutine != null)
        {
            StopCoroutine(typewriterRoutine);
            typewriterRoutine = null;
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StoryLaunchData.ClearAll();
        SceneManager.LoadScene(titleSceneName);
    }

    private IEnumerator TypewriterSequence()
    {
        Prepare(pauseTitleText, titleFull);
        Prepare(backToMenuText, backFull);
        Prepare(resumeText, resumeFull);

        yield return TypeText(pauseTitleText);
        yield return new WaitForSecondsRealtime(delayBetweenLines);
        yield return TypeText(backToMenuText);
        yield return new WaitForSecondsRealtime(delayBetweenLines);
        yield return TypeText(resumeText);

        typewriterRoutine = null;
    }

    private static void Prepare(TMP_Text text, string full)
    {
        if (text == null)
            return;
        text.text = full;
        text.maxVisibleCharacters = 0;
        text.ForceMeshUpdate();
    }

    private IEnumerator TypeText(TMP_Text text)
    {
        if (text == null)
            yield break;

        text.ForceMeshUpdate();
        int total = text.textInfo.characterCount;
        for (int i = 1; i <= total; i++)
        {
            text.maxVisibleCharacters = i;
            if (typewriterCharDelay > 0f)
                yield return new WaitForSecondsRealtime(typewriterCharDelay);
        }
        text.maxVisibleCharacters = int.MaxValue;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
