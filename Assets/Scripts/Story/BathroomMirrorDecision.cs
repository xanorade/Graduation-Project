using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BathroomMirrorDecision : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private Button lookMirrorButton;
    [SerializeField] private Button yellAtDollsButton;
    [SerializeField] private CanvasGroup fadeCanvasGroup;

    [Header("Dialogue References")]
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private DialogueSequence introDialogue;
    [SerializeField] private DialogueSequence lookMirrorDialogue;
    [SerializeField] private DialogueSequence yellAtDollsDialogue;

    [Header("Scene & Story References")]
    [SerializeField] private DoorInteractable bathroomDoor;
    [SerializeField] private EndingData mirrorEndingData;
    [SerializeField] private StoryStateSnapshot chaseStartSnapshot;

    [Header("Mirror Cinematic")]
    [SerializeField] private CabinetDoorController cabinetDoor;
    [SerializeField] private CameraShakeController cameraShake;
    [SerializeField] private Transform mirrorLookTarget;
    [SerializeField] private bool orientCameraToMirror = true;
    [SerializeField] private float cameraOrientDuration = 0.8f;
    [SerializeField] private float postCloseDelay = 0.35f;
    [SerializeField] private float shakeDuration = 2.4f;
    [SerializeField] private float shakePosIntensity = 0.022f;
    [SerializeField] private float shakeRotIntensity = 1.6f;
    [SerializeField] private float shakeFrequency = 18f;

    [Header("Player References (Optional)")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInteractor playerInteractor;
    [SerializeField] private PlayerHiding playerHiding;

    [Header("Fade Settings")]
    [SerializeField] private float mirrorFadeDuration = 1.2f;

    [Header("Mirror Reveal & Faint")]
    [SerializeField] private Renderer mirrorQuadRenderer;
    [SerializeField] private float mirrorRevealDuration = 0.75f;
    [SerializeField] private float mirrorPeakEmission = 0.45f;
    [SerializeField] private float preFaintHoldDuration = 0.35f;
    [SerializeField] private bool enableFaintCameraDrop = true;
    [SerializeField] private float faintDropY = -0.35f;
    [SerializeField] private float faintRollZ = 14f;
    [SerializeField] private float faintDuration = 1.2f;

    private static readonly int BaseColorPropId = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionColorPropId = Shader.PropertyToID("_EmissionColor");
    private MaterialPropertyBlock mirrorPropBlock;

    private bool decisionStarted;
    private bool awaitingChoice;
    private bool choiceMade;

    private void Awake()
    {
        if (choicePanel != null)
            choicePanel.SetActive(false);

        if (lookMirrorButton != null &&
            lookMirrorButton.onClick.GetPersistentEventCount() == 0)
        {
            lookMirrorButton.onClick.AddListener(OnChooseLookMirror);
        }

        if (yellAtDollsButton != null &&
            yellAtDollsButton.onClick.GetPersistentEventCount() == 0)
        {
            yellAtDollsButton.onClick.AddListener(OnChooseYellAtDolls);
        }

        ApplyMirrorReveal(0f);
    }

    private void Start()
    {
        ApplyMirrorReveal(0f);
    }

    private void ApplyMirrorReveal(float t)
    {
        if (mirrorQuadRenderer == null)
            return;

        if (mirrorPropBlock == null)
            mirrorPropBlock = new MaterialPropertyBlock();

        float clamped = Mathf.Clamp01(t);
        Color baseColor = Color.Lerp(Color.black, Color.white, clamped);
        Color emissionColor = Color.Lerp(Color.black, Color.white * mirrorPeakEmission, clamped);

        mirrorQuadRenderer.GetPropertyBlock(mirrorPropBlock);
        mirrorPropBlock.SetColor(BaseColorPropId, baseColor);
        mirrorPropBlock.SetColor(EmissionColorPropId, emissionColor);
        mirrorQuadRenderer.SetPropertyBlock(mirrorPropBlock);
    }

    private void Update()
    {
        if (!awaitingChoice || choiceMade || Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame ||
            Keyboard.current.numpad1Key.wasPressedThisFrame)
        {
            OnChooseLookMirror();
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame ||
                 Keyboard.current.numpad2Key.wasPressedThisFrame)
        {
            OnChooseYellAtDolls();
        }
    }

    private void ResolveReferences()
    {
        if (dialogueManager == null)
        {
            dialogueManager = FindFirstObjectByType<DialogueManager>(
                FindObjectsInactive.Include
            );
        }

        if (playerController == null)
        {
            playerController = FindFirstObjectByType<PlayerController>(
                FindObjectsInactive.Include
            );
        }

        if (playerInteractor == null)
        {
            playerInteractor = FindFirstObjectByType<PlayerInteractor>(
                FindObjectsInactive.Include
            );
        }

        if (playerHiding == null)
        {
            playerHiding = FindFirstObjectByType<PlayerHiding>(
                FindObjectsInactive.Include
            );
        }

        if (cabinetDoor == null)
        {
            cabinetDoor = FindFirstObjectByType<CabinetDoorController>(
                FindObjectsInactive.Include
            );
        }

        if (cameraShake == null)
        {
            cameraShake = FindFirstObjectByType<CameraShakeController>(
                FindObjectsInactive.Include
            );
        }
    }

    private void LockPlayerControls()
    {
        if (playerController != null)
            playerController.enabled = false;

        if (playerInteractor != null)
            playerInteractor.SetInteractionLocked(true);

        if (playerHiding != null)
            playerHiding.enabled = false;
    }

    public void BeginDecision()
    {
        if (decisionStarted || choiceMade)
            return;

        decisionStarted = true;

        ResolveReferences();

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.DiscoverNode("decision_dolls");
            SaveManager.Instance.DiscoverNode("route_dolls");
            SaveManager.Instance.DiscoverNode("decision_mirror");
            SaveManager.Instance.SetChoice("take_dolls");
        }

        LockPlayerControls();

        bool dialogueStarted = false;
        if (dialogueManager != null && introDialogue != null)
        {
            dialogueStarted = dialogueManager.PlayDialogue(
                introDialogue,
                null,
                ShowChoiceUI
            );
        }

        if (!dialogueStarted)
        {
            ShowChoiceUI();
        }
    }

    private void ShowChoiceUI()
    {
        ResolveReferences();
        LockPlayerControls();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        awaitingChoice = true;

        if (choicePanel != null)
            choicePanel.SetActive(true);
    }

    public void OnChooseLookMirror()
    {
        if (!awaitingChoice || choiceMade)
            return;

        choiceMade = true;
        awaitingChoice = false;

        if (choicePanel != null)
            choicePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.DiscoverNode("route_mirror");
            SaveManager.Instance.SetChoice("look_mirror");
        }

        LockPlayerControls();
        StartCoroutine(LookMirrorCinematicSequence());
    }

    private IEnumerator LookMirrorCinematicSequence()
    {
        ResolveReferences();

        Transform lookTarget = mirrorLookTarget != null
            ? mirrorLookTarget
            : (mirrorQuadRenderer != null ? mirrorQuadRenderer.transform : null);

        if (orientCameraToMirror && lookTarget != null)
            StartCoroutine(OrientCameraToTarget(lookTarget, cameraOrientDuration));

        if (cabinetDoor != null)
            yield return StartCoroutine(cabinetDoor.CloseDoorRoutine());

        if (postCloseDelay > 0f)
            yield return new WaitForSecondsRealtime(postCloseDelay);

        if (cameraShake != null)
            cameraShake.StartContinuousShake(shakePosIntensity, shakeRotIntensity, shakeFrequency);

        if (mirrorQuadRenderer != null)
        {
            float elapsed = 0f;
            float safeReveal = Mathf.Max(0.01f, mirrorRevealDuration);
            while (elapsed < safeReveal)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / safeReveal));
                ApplyMirrorReveal(t);
                yield return null;
            }
            ApplyMirrorReveal(1f);
        }

        bool dialogueStarted = false;
        if (dialogueManager != null && lookMirrorDialogue != null)
        {
            dialogueStarted = dialogueManager.PlayDialogue(
                lookMirrorDialogue,
                null,
                StartMirrorEndingFade
            );
        }

        if (!dialogueStarted)
        {
            StartMirrorEndingFade();
        }
    }

    private IEnumerator OrientCameraToTarget(Transform target, float duration)
    {
        if (playerController == null || target == null)
            yield break;

        Camera cam = playerController.GetComponentInChildren<Camera>(true);
        Transform playerTr = playerController.transform;

        Vector3 toTarget = target.position - (cam != null ? cam.transform.position : playerTr.position);
        Vector3 flatDir = new Vector3(toTarget.x, 0f, toTarget.z);

        Quaternion startPlayerRot = playerTr.rotation;
        Quaternion targetPlayerRot = flatDir.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(flatDir.normalized, Vector3.up)
            : startPlayerRot;

        Quaternion startCamRot = cam != null ? cam.transform.localRotation : Quaternion.identity;
        Quaternion targetCamRot = startCamRot;
        if (cam != null && toTarget.sqrMagnitude > 0.0001f)
        {
            float flatDist = flatDir.magnitude;
            float pitch = -Mathf.Atan2(toTarget.y, flatDist) * Mathf.Rad2Deg;
            pitch = Mathf.Clamp(pitch, -65f, 65f);
            targetCamRot = Quaternion.Euler(pitch, 0f, 0f);
        }

        float elapsed = 0f;
        float safeDuration = Mathf.Max(0.01f, duration);

        while (elapsed < safeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / safeDuration));

            playerTr.rotation = Quaternion.Slerp(startPlayerRot, targetPlayerRot, t);
            if (cam != null)
                cam.transform.localRotation = Quaternion.Slerp(startCamRot, targetCamRot, t);

            yield return null;
        }

        playerTr.rotation = targetPlayerRot;
        if (cam != null)
        {
            cam.transform.localRotation = targetCamRot;
            playerController.SyncLookAngleFromCamera();
        }
    }

    private void StartMirrorEndingFade()
    {
        StartCoroutine(MirrorEndingSequence());
    }

    private IEnumerator MirrorEndingSequence()
    {
        ResolveReferences();

        if (preFaintHoldDuration > 0f)
            yield return new WaitForSecondsRealtime(preFaintHoldDuration);

        Transform pivot = cameraShake != null ? cameraShake.transform : null;
        Vector3 basePivotPos = pivot != null ? pivot.localPosition : Vector3.zero;
        Quaternion basePivotRot = pivot != null ? pivot.localRotation : Quaternion.identity;
        Vector3 dropPosOffset = new Vector3(0f, faintDropY, 0f);
        Quaternion dropRotOffset = Quaternion.Euler(8f, 0f, faintRollZ);

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.gameObject.SetActive(true);
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = true;
        }

        float totalDuration = enableFaintCameraDrop
            ? Mathf.Max(mirrorFadeDuration, faintDuration)
            : mirrorFadeDuration;
        float elapsed = 0f;

        while (elapsed < totalDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            if (fadeCanvasGroup != null)
            {
                float ft = mirrorFadeDuration <= 0f
                    ? 1f
                    : Mathf.Clamp01(elapsed / mirrorFadeDuration);
                fadeCanvasGroup.alpha = ft;
            }

            if (enableFaintCameraDrop)
            {
                float dt = faintDuration <= 0f
                    ? 1f
                    : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / faintDuration));

                if (cameraShake != null)
                {
                    cameraShake.SetExternalOffset(
                        Vector3.Lerp(Vector3.zero, dropPosOffset, dt),
                        Quaternion.Slerp(Quaternion.identity, dropRotOffset, dt)
                    );
                }
                else if (pivot != null)
                {
                    pivot.localPosition = basePivotPos + dropPosOffset * dt;
                    pivot.localRotation = basePivotRot * Quaternion.Slerp(Quaternion.identity, dropRotOffset, dt);
                }
            }

            yield return null;
        }

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 1f;
            fadeCanvasGroup.blocksRaycasts = false;
        }

        // Screen is completely black: stop shake and reset CameraPivot cleanly before ending screen.
        if (cameraShake != null)
        {
            cameraShake.StopShake();
        }
        else if (pivot != null)
        {
            pivot.localPosition = basePivotPos;
            pivot.localRotation = basePivotRot;
        }

        EndingManager endingManager = EndingManager.Instance;
        if (endingManager == null)
        {
            endingManager = FindFirstObjectByType<EndingManager>();
        }

        if (endingManager != null)
        {
            endingManager.CompleteEnding(mirrorEndingData);
        }
        else
        {
            Debug.LogError("BathroomMirrorDecision: EndingManager bulunamadı!", this);
        }
    }

    public void OnChooseYellAtDolls()
    {
        if (!awaitingChoice || choiceMade)
            return;

        choiceMade = true;
        awaitingChoice = false;

        if (choicePanel != null)
            choicePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.DiscoverNode("route_no_mirror");
            SaveManager.Instance.SetChoice("ignore_mirror");
            SaveManager.Instance.SetFlag("chase_ready");
        }

        ResolveReferences();

        bool dialogueStarted = false;
        if (dialogueManager != null && yellAtDollsDialogue != null)
        {
            dialogueStarted = dialogueManager.PlayDialogue(
                yellAtDollsDialogue,
                null,
                CompleteYellAtDolls
            );
        }

        if (!dialogueStarted)
        {
            CompleteYellAtDolls();
        }
    }

    private void CompleteYellAtDolls()
    {
        if (bathroomDoor != null)
            bathroomDoor.SetCanOpen(true);

        if (chaseStartSnapshot != null)
            StoryLaunchData.SetCheckpoint(chaseStartSnapshot);

        ResolveReferences();

        if (playerController != null)
            playerController.enabled = true;

        if (playerInteractor != null)
        {
            playerInteractor.enabled = true;
            playerInteractor.SetInteractionLocked(false);
        }

        if (playerHiding != null)
            playerHiding.enabled = true;
    }
}
