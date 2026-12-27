
using UnityEngine;

public class ObjectAudio : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource idleSource;
    [SerializeField] private AudioSource interactionSource;

    [Header("Idle Sound")]
    [SerializeField] private AudioClip idleClip;
    [SerializeField] private bool playIdleOnAwake = true;

    [Header("Interaction Sounds")]
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;
    [SerializeField] private AudioClip interactionClip;

    private void Awake()
    {
        SetupAudioSource(idleSource);
        SetupAudioSource(interactionSource);

        if (idleSource != null)
        {
            idleSource.clip = idleClip;
            idleSource.loop = true;
            idleSource.playOnAwake = false;
        }

        if (interactionSource != null)
        {
            interactionSource.playOnAwake = false;
        }
    }

    private void Start()
    {
        if (playIdleOnAwake)
            StartIdle();
    }

    private void SetupAudioSource(AudioSource source)
    {
        if (source == null)
            return;

        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = 1f;
        source.maxDistance = 10f;
    }

    public void StartIdle()
    {
        if (idleSource == null || idleClip == null)
            return;

        if (!idleSource.isPlaying)
            idleSource.Play();
    }

    public void StopIdle()
    {
        if (idleSource != null && idleSource.isPlaying)
            idleSource.Stop();
    }

    public void PlayOpenSound()
    {
        PlayInteraction(openClip);
    }

    public void PlayCloseSound()
    {
        PlayInteraction(closeClip);
    }

    public void PlayInteractionSound()
    {
        PlayInteraction(interactionClip);
    }

    private void PlayInteraction(AudioClip clip)
    {
        if (interactionSource == null || clip == null)
            return;

        interactionSource.PlayOneShot(clip);
    }
}
