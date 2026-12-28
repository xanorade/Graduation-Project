
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    [Header("Inner Monologue")]
    [SerializeField] private GameObject innerMonologuePanel;
    [SerializeField] private TMP_Text innerMonologueText;

    [Header("Inspection")]
    [SerializeField] private GameObject inspectionPanel;
    [SerializeField] private TMP_Text inspectionText;

    [Header("Conversation")]
    [SerializeField] private GameObject conversationPanel;
    [SerializeField] private TMP_Text speakerNameText;
    [SerializeField] private TMP_Text conversationText;

    [Header("Text Blip Audio")]
    [SerializeField] private AudioSource textBlipSource;
    [SerializeField] private AudioClip defaultBlipClip;
    [SerializeField] private int charactersPerBlip = 2;
    [SerializeField] private float minTimeBetweenBlips = 0.045f;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.04f;
    [SerializeField] private float dollsPitchMultiplier = 1.45f;
    [Range(0f, 1f)]
    [SerializeField] private float blipVolume = 0.5f;

    private bool typingWasSkipped;
    private float lastBlipTime = -999f;

    private void Awake()
    {
        HideAll();
    }

    public IEnumerator PlayLine(
        DialogueType type,
        DialogueLine line,
        bool advanceWithInput)
    {
        if (line == null)
            yield break;

        HideAll();

        TMP_Text targetText = null;

        switch (type)
        {
            case DialogueType.InnerMonologue:

                innerMonologuePanel.SetActive(true);
                targetText = innerMonologueText;
                break;

            case DialogueType.Inspection:

                inspectionPanel.SetActive(true);
                targetText = inspectionText;
                break;

            case DialogueType.Conversation:

                conversationPanel.SetActive(true);
                targetText = conversationText;

                if (speakerNameText != null)
                    speakerNameText.text = line.SpeakerName;

                break;
        }

        if (targetText == null)
        {
            Debug.LogError("Dialogue UI text reference is missing!");
            HideAll();
            yield break;
        }

        targetText.gameObject.SetActive(true);

        if (type == DialogueType.Conversation &&
            speakerNameText != null)
        {
            speakerNameText.gameObject.SetActive(true);
        }

        targetText.text = line.DialogueText;
        targetText.maxVisibleCharacters = 0;

        targetText.ForceMeshUpdate();

        yield return null;

        typingWasSkipped = false;

        switch (line.RevealMode)
        {
            case DialogueRevealMode.Instant:

                ShowAllCharacters(targetText);
                break;

            case DialogueRevealMode.CharacterByCharacter:

                yield return RevealCharacters(
                    targetText,
                    line
                );
                break;

            case DialogueRevealMode.WordByWord:

                yield return RevealWords(
                    targetText,
                    line
                );
                break;
        }

        if (advanceWithInput)
        {
            if (typingWasSkipped)
                yield return WaitForKeyRelease();

            yield return WaitForAdvanceInput();
        }
        else
        {
            yield return new WaitForSecondsRealtime(
                line.Duration
            );
        }

        HideAll();
    }

    private IEnumerator RevealCharacters(
        TMP_Text targetText,
        DialogueLine line)
    {
        int totalCharacters =
            targetText.textInfo.characterCount;

        float delay =
            1f / Mathf.Max(1f, line.CharactersPerSecond);

        int speakableCount = 0;
        int interval = Mathf.Max(1, charactersPerBlip);

        targetText.maxVisibleCharacters = 0;

        for (int i = 1; i <= totalCharacters; i++)
        {
            if (WasAdvancePressed())
            {
                StopBlip();
                ShowAllCharacters(targetText);
                typingWasSkipped = true;
                yield break;
            }

            targetText.maxVisibleCharacters = i;

            char ch = targetText.textInfo.characterInfo[i - 1].character;
            if (!char.IsWhiteSpace(ch) && !char.IsPunctuation(ch))
            {
                speakableCount++;
                if (speakableCount % interval == 0)
                {
                    TryPlayBlip(line);
                }
            }

            yield return new WaitForSecondsRealtime(delay);
        }

        StopBlip();
        ShowAllCharacters(targetText);
    }

    private IEnumerator RevealWords(
        TMP_Text targetText,
        DialogueLine line)
    {
        targetText.ForceMeshUpdate();

        int wordCount = targetText.textInfo.wordCount;
        int totalCharacters = targetText.textInfo.characterCount;

        float delay =
            1f / Mathf.Max(1f, line.WordsPerSecond);

        targetText.maxVisibleCharacters = 0;

        if (wordCount == 0)
        {
            StopBlip();
            ShowAllCharacters(targetText);
            yield break;
        }

        for (int i = 0; i < wordCount; i++)
        {
            if (WasAdvancePressed())
            {
                StopBlip();
                ShowAllCharacters(targetText);
                typingWasSkipped = true;
                yield break;
            }

            TMP_WordInfo wordInfo = targetText.textInfo.wordInfo[i];
            int lastCharacterIndex = wordInfo.lastCharacterIndex;

            targetText.maxVisibleCharacters =
                lastCharacterIndex + 1;

            int firstCharIndex = wordInfo.firstCharacterIndex;
            if (firstCharIndex >= 0 && firstCharIndex < totalCharacters)
            {
                char ch = targetText.textInfo.characterInfo[firstCharIndex].character;
                if (!char.IsWhiteSpace(ch) && !char.IsPunctuation(ch))
                {
                    TryPlayBlip(line);
                }
            }

            yield return new WaitForSecondsRealtime(delay);
        }

        StopBlip();
        ShowAllCharacters(targetText);
    }

    private void TryPlayBlip(DialogueLine line)
    {
        if (textBlipSource == null)
            return;

        if (Time.unscaledTime - lastBlipTime < minTimeBetweenBlips)
            return;

        AudioClip clip = (line != null && line.VoiceClip != null)
            ? line.VoiceClip
            : defaultBlipClip;

        if (clip == null)
            return;

        float pitchMult = (line != null && line.BlipPitchMultiplier > 0.01f)
            ? line.BlipPitchMultiplier
            : 1f;

        if (Mathf.Approximately(pitchMult, 1f) &&
            line != null &&
            !string.IsNullOrEmpty(line.SpeakerName))
        {
            string speakerLower = line.SpeakerName.ToLowerInvariant();
            if (speakerLower.Contains("doll") || speakerLower.Contains("bebek"))
            {
                pitchMult = dollsPitchMultiplier;
            }
        }

        textBlipSource.Stop();
        textBlipSource.clip = clip;
        textBlipSource.pitch = Mathf.Clamp(
            Random.Range(minPitch, maxPitch) * pitchMult,
            0.5f,
            2.5f
        );
        textBlipSource.volume = blipVolume;
        textBlipSource.Play();

        lastBlipTime = Time.unscaledTime;
    }

    private void StopBlip()
    {
        if (textBlipSource != null)
            textBlipSource.Stop();
    }

    private void ShowAllCharacters(TMP_Text targetText)
    {
        targetText.maxVisibleCharacters =
            targetText.textInfo.characterCount;
    }

    private bool WasAdvancePressed()
    {
        if (Keyboard.current == null)
            return false;

        return Keyboard.current.eKey.wasPressedThisFrame ||
               Keyboard.current.spaceKey.wasPressedThisFrame;
    }

    private IEnumerator WaitForAdvanceInput()
    {
        while (!WasAdvancePressed())
        {
            yield return null;
        }

        yield return WaitForKeyRelease();
    }

    private IEnumerator WaitForKeyRelease()
    {
        while (Keyboard.current != null &&
              (Keyboard.current.eKey.isPressed ||
               Keyboard.current.spaceKey.isPressed))
        {
            yield return null;
        }
    }

    public void HideAll()
    {
        StopBlip();

        if (innerMonologuePanel != null)
            innerMonologuePanel.SetActive(false);

        if (inspectionPanel != null)
            inspectionPanel.SetActive(false);

        if (conversationPanel != null)
            conversationPanel.SetActive(false);
    }
}