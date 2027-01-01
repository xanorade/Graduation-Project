
using UnityEngine;
using UnityEngine.AI;

public class MomAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MomChase momChase;
    [SerializeField] private NavMeshAgent agent;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource walkingSource;
    [SerializeField] private AudioSource chaseSource;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float walkingVolume = 0.7f;

    [Range(0f, 1f)]
    [SerializeField] private float chaseVolume = 0.85f;

    [Header("Settings")]
    [SerializeField] private float movementThreshold = 0.1f;
    [SerializeField] private float fadeDuration = 0.3f;

    private float currentWalkingVolume;
    private float currentChaseVolume;

    private void Awake()
    {
        if (momChase == null)
            momChase = GetComponent<MomChase>();

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        SetupAudioSource(walkingSource);
        SetupAudioSource(chaseSource);
    }

    private void OnEnable()
    {
        EnsureSourcesPlaying();
    }

    private void Start()
    {
        EnsureSourcesPlaying();
    }

    private void EnsureSourcesPlaying()
    {
        StartLoopingSource(walkingSource);
        StartLoopingSource(chaseSource);
    }

    private void StartLoopingSource(AudioSource source)
    {
        if (source == null || source.clip == null)
            return;

        source.loop = true;

        if (!source.isPlaying)
            source.Play();
    }

    private void Update()
    {
        if (agent == null || momChase == null)
            return;

        bool isMoving =
            momChase.enabled &&
            agent.isOnNavMesh &&
            !agent.isStopped &&
            agent.velocity.sqrMagnitude >
            movementThreshold * movementThreshold;

        bool isChasing =
            momChase.IsPlayerVisible;

        float targetWalkingVolume = 0f;
        float targetChaseVolume = 0f;

        if (isMoving)
        {
            if (isChasing)
            {
                targetChaseVolume = chaseVolume;
            }
            else
            {
                targetWalkingVolume = walkingVolume;
            }
        }

        float fadeSpeed = fadeDuration > 0f
            ? 1f / fadeDuration
            : 1000f;

        currentWalkingVolume = Mathf.MoveTowards(
            currentWalkingVolume,
            targetWalkingVolume,
            fadeSpeed * Time.deltaTime
        );

        currentChaseVolume = Mathf.MoveTowards(
            currentChaseVolume,
            targetChaseVolume,
            fadeSpeed * Time.deltaTime
        );

        if (walkingSource != null)
            walkingSource.volume = currentWalkingVolume;

        if (chaseSource != null)
            chaseSource.volume = currentChaseVolume;
    }

    private void SetupAudioSource(AudioSource source)
    {
        if (source == null)
            return;

        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = 1f;
        source.maxDistance = 15f;
        source.volume = 0f;
    }
}
