
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WindowAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private AudioSource audioSource;

    [Header("Distance Settings")]
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 12f;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float minVolume = 0f;

    [Range(0f, 1f)]
    [SerializeField] private float maxVolume = 0.8f;

    [SerializeField] private float fadeSpeed = 3f;

    private float targetVolume;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Custom;
        audioSource.minDistance = 0f;
        audioSource.maxDistance = maxDistance;

        audioSource.SetCustomCurve(
            AudioSourceCurveType.CustomRolloff,
            AnimationCurve.Linear(0f, 1f, 1f, 1f)
        );

        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = 0f;

        if (audioSource.clip != null)
            audioSource.Play();
    }

    private void Start()
    {
        if (player == null)
        {
            PlayerController pc = FindFirstObjectByType<PlayerController>();
            if (pc != null)
                player = pc.transform;
        }
    }

    private void Update()
    {
        if (player == null || audioSource == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance >= maxDistance)
        {
            targetVolume = minVolume;
        }
        else
        {
            float proximity = 1f - Mathf.InverseLerp(
                minDistance,
                maxDistance,
                distance
            );

            targetVolume = Mathf.Lerp(
                minVolume,
                maxVolume,
                proximity
            );
        }

        audioSource.volume = Mathf.MoveTowards(
            audioSource.volume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );
    }
}
