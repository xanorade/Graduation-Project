using System.Collections;
using UnityEngine;

public class BathroomTowelInteractable : MonoBehaviour, IInteractable
{
    [Header("Interaction")]
    [SerializeField] private string promptText = "Dry Hands";
    [SerializeField] private float dryDuration = 0.6f;

    [Header("Audio (Optional)")]
    [SerializeField] private AudioSource dryAudioSource;
    [SerializeField] private AudioClip dryClip;
    [SerializeField] private float dryVolume = 0.7f;

    [Header("Story Trigger")]
    [SerializeField] private BathroomMirrorDecision mirrorDecision;

    private bool isDryAvailable;
    private bool isDrying;
    private bool hasDried;

    public void EnableDry()
    {
        if (hasDried)
            return;

        isDryAvailable = true;
    }

    public string GetPromptText()
    {
        return promptText;
    }

    public bool CanInteract()
    {
        return isDryAvailable && !isDrying && !hasDried;
    }

    public void Interact()
    {
        if (!CanInteract())
            return;

        StartCoroutine(DryHandsRoutine());
    }

    private IEnumerator DryHandsRoutine()
    {
        isDrying = true;

        if (dryAudioSource != null && dryClip != null)
            dryAudioSource.PlayOneShot(dryClip, dryVolume);

        if (dryDuration > 0f)
            yield return new WaitForSeconds(dryDuration);

        hasDried = true;
        isDrying = false;
        isDryAvailable = false;

        bool hasDolls = StoryInventory.Instance != null &&
                        StoryInventory.Instance.HasItem("dolls");

        if (hasDolls && mirrorDecision != null)
        {
            mirrorDecision.BeginDecision();
        }
    }
}
