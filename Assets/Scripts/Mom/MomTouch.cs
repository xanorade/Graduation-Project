
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MomTouchDeath : MonoBehaviour
{
    [Header("Death Screen")]
    [SerializeField] private CanvasGroup deathScreen;

    [Header("Mom")]
    [SerializeField] private MomChase mom;
    [SerializeField] private Transform momHead;

    [Header("Catch Camera")]
    [SerializeField] private float cameraMoveDuration = 0.6f;
    [SerializeField] private float cameraLookOffsetY = 0.1f;
    [SerializeField] private float cameraApproachDistance = 0.45f;
    [SerializeField] private float cameraHeightLift = 0.15f;

    [Header("Death Settings")]
    [SerializeField] private float catchAnimDelay = 1.5f;
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private float blackScreenDuration = 2f;

    [Header("Debug")]
    [SerializeField] private bool isPlayerDead = false;

    private void Awake()
    {
        if (deathScreen != null)
        {
            deathScreen.alpha = 0f;
            deathScreen.interactable = false;
            deathScreen.blocksRaycasts = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isPlayerDead)
            return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        isPlayerDead = true;

        if (mom == null)
            mom = GetComponentInParent<MomChase>();

        if (mom != null)
            mom.OnCaught();

        StartCoroutine(DeathSequence(player));
    }

    private IEnumerator DeathSequence(PlayerController player)
    {
        if (player != null)
            player.enabled = false;

        PlayerInteractor interactor =
            player.GetComponent<PlayerInteractor>();

        if (interactor != null)
            interactor.SetInteractionLocked(true);

        PlayerHiding hiding =
            player.GetComponent<PlayerHiding>();

        if (hiding != null)
            hiding.enabled = false;

        if (deathScreen == null)
        {
            Debug.LogError(
                "DeathScreen CanvasGroup atanmamis!",
                this
            );

            yield break;
        }

        yield return CatchCameraSequence(player);

        deathScreen.gameObject.SetActive(true);
        deathScreen.alpha = 0f;
        deathScreen.blocksRaycasts = true;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = fadeDuration > 0f
                ? Mathf.Clamp01(elapsed / fadeDuration)
                : 1f;

            deathScreen.alpha = progress;

            yield return null;
        }

        deathScreen.alpha = 1f;

        yield return new WaitForSecondsRealtime(
            blackScreenDuration
        );

        if (StoryLaunchData.ActiveCheckpointSnapshot != null)
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.RestoreCheckpoint(
                    StoryLaunchData.ActiveCheckpointSnapshot
                );
            }

            StoryLaunchData.SelectedSnapshot =
                StoryLaunchData.ActiveCheckpointSnapshot;
            StoryLaunchData.SkipWakeUpIntro = true;
        }
        else
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.StartNewRun();
            }

            StoryLaunchData.ClearAll();
        }

        string currentScene =
            SceneManager.GetActiveScene().name;

        SceneManager.LoadScene(currentScene);
    }

    private IEnumerator CatchCameraSequence(PlayerController player)
    {
        Transform camPivot = null;

        if (player != null)
        {
            camPivot = player.transform.Find("CameraPivot");

            if (camPivot == null)
            {
                Camera cam = player.GetComponentInChildren<Camera>();
                if (cam != null)
                    camPivot = cam.transform;
            }
        }

        if (momHead == null && mom != null)
        {
            Animator momAnimator = mom.GetComponentInChildren<Animator>();
            if (momAnimator != null && momAnimator.isHuman)
                momHead = momAnimator.GetBoneTransform(HumanBodyBones.Head);
        }

        // Kamera veya kafa yoksa sadece bekle.
        if (camPivot == null || momHead == null)
        {
            yield return new WaitForSeconds(catchAnimDelay);
            yield break;
        }

        Vector3 startPos = camPivot.position;
        float elapsed = 0f;

        while (elapsed < catchAnimDelay)
        {
            elapsed += Time.deltaTime;

            Vector3 lookTarget =
                momHead.position + Vector3.up * cameraLookOffsetY;

            // Kafa yönünde yatay olarak yaklaş, kafanın içine girme.
            Vector3 toHead = lookTarget - startPos;
            Vector3 toHeadFlat = Vector3.ProjectOnPlane(toHead, Vector3.up);
            float flatDist = toHeadFlat.magnitude;
            float approach = Mathf.Min(
                cameraApproachDistance,
                Mathf.Max(0f, flatDist - 0.2f));

            Vector3 targetPos = startPos + Vector3.up * cameraHeightLift;
            if (flatDist > 0.0001f)
                targetPos += toHeadFlat / flatDist * approach;

            float t = cameraMoveDuration > 0f
                ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / cameraMoveDuration))
                : 1f;

            camPivot.position = Vector3.Lerp(startPos, targetPos, t);

            Vector3 lookDir = lookTarget - camPivot.position;
            if (lookDir.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir, Vector3.up);
                float rotT = cameraMoveDuration > 0f
                    ? Mathf.Clamp01(Time.deltaTime / (cameraMoveDuration * 0.25f))
                    : 1f;
                camPivot.rotation = Quaternion.Slerp(camPivot.rotation, targetRot, rotT);
            }

            yield return null;
        }
    }
}
