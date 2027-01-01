using System.Collections;
using UnityEngine;

public class BathroomSinkInteractable : MonoBehaviour, IInteractable
{
    [Header("Interaction")]
    [SerializeField] private string promptText = "Wash Hands";
    [SerializeField] private float washDuration = 2.2f;

    [Header("Audio")]
    [SerializeField] private AudioSource washAudioSource;
    [SerializeField] private AudioClip washClip;
    [SerializeField] private float washVolume = 0.7f;

    [Header("Next Step")]
    [SerializeField] private BathroomTowelInteractable towelInteractable;

    private bool isWashAvailable;
    private bool isWashing;
    private bool hasWashed;

    public void EnableWash()
    {
        if (hasWashed)
            return;

        isWashAvailable = true;
    }

    public string GetPromptText()
    {
        return promptText;
    }

    public bool CanInteract()
    {
        return isWashAvailable && !isWashing && !hasWashed;
    }

    public void Interact()
    {
        if (!CanInteract())
            return;

        StartCoroutine(WashHandsRoutine());
    }

    private IEnumerator WashHandsRoutine()
    {
        isWashing = true;

        if (washAudioSource != null && washClip != null)
            washAudioSource.PlayOneShot(washClip, washVolume);

        if (washDuration > 0f)
            yield return new WaitForSeconds(washDuration);

        hasWashed = true;
        isWashing = false;
        isWashAvailable = false;

        if (towelInteractable != null)
            towelInteractable.EnableDry();
    }
}
