using UnityEngine;

public class PlayerFootstepAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerHiding playerHiding;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private AudioSource footstepSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip[] stepClips;

    [Header("Step Intervals")]
    [SerializeField] private float walkStepInterval = 0.52f;
    [SerializeField] private float runStepInterval = 0.32f;
    [SerializeField] private float crouchStepInterval = 0.68f;
    [SerializeField] private float resumeStepDelay = 0.15f;

    [Header("Volume & Pitch")]
    [Range(0f, 1f)]
    [SerializeField] private float walkVolume = 0.55f;
    [Range(0f, 1f)]
    [SerializeField] private float runVolume = 0.78f;
    [Range(0f, 1f)]
    [SerializeField] private float crouchVolume = 0.28f;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;

    [Header("Movement Threshold")]
    [SerializeField] private float minMoveSpeed = 0.35f;

    private float stepTimer;
    private int nextClipIndex;

    private void Awake()
    {
        if (playerController == null)
            playerController = GetComponent<PlayerController>();

        if (playerHiding == null)
            playerHiding = GetComponent<PlayerHiding>();

        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        stepTimer = resumeStepDelay;
    }

    private void Update()
    {
        if (footstepSource == null ||
            stepClips == null ||
            stepClips.Length == 0)
        {
            return;
        }

        if (playerController == null ||
            !playerController.isActiveAndEnabled ||
            (playerHiding != null && playerHiding.IsHiding) ||
            characterController == null ||
            !characterController.enabled ||
            !characterController.isGrounded)
        {
            stepTimer = resumeStepDelay;
            return;
        }

        Vector3 horizontalVelocity = characterController.velocity;
        horizontalVelocity.y = 0f;

        if (horizontalVelocity.magnitude < minMoveSpeed)
        {
            stepTimer = resumeStepDelay;
            return;
        }

        float currentInterval;
        float currentVolume;

        if (playerController.IsCrouching)
        {
            currentInterval = crouchStepInterval;
            currentVolume = crouchVolume;
        }
        else if (playerController.IsSprinting)
        {
            currentInterval = runStepInterval;
            currentVolume = runVolume;
        }
        else
        {
            currentInterval = walkStepInterval;
            currentVolume = walkVolume;
        }

        if (stepTimer > currentInterval)
            stepTimer = currentInterval;

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            AudioClip clip = stepClips[nextClipIndex];
            nextClipIndex = (nextClipIndex + 1) % stepClips.Length;

            if (clip != null)
            {
                footstepSource.pitch = Random.Range(minPitch, maxPitch);
                footstepSource.PlayOneShot(clip, currentVolume);
            }

            stepTimer = currentInterval;
        }
    }
}
