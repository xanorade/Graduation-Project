
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    private const string MASTER_VOLUME = "MasterVolume";
    private const string AMBIENT_VOLUME = "AmbientVolume";
    private const string SFX_VOLUME = "SFXVolume";
    private const string PLAYER_VOLUME = "PlayerVolume";
    private const string UI_VOLUME = "UIVolume";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SetMasterVolume(float value)
    {
        SetVolume(MASTER_VOLUME, value);
    }

    public void SetAmbientVolume(float value)
    {
        SetVolume(AMBIENT_VOLUME, value);
    }

    public void SetSFXVolume(float value)
    {
        SetVolume(SFX_VOLUME, value);
    }

    public void SetPlayerVolume(float value)
    {
        SetVolume(PLAYER_VOLUME, value);
    }

    public void SetUIVolume(float value)
    {
        SetVolume(UI_VOLUME, value);
    }

    private void SetVolume(string parameter, float value)
    {
        if (audioMixer == null)
            return;

        float decibels = value <= 0.0001f
            ? -80f
            : Mathf.Log10(value) * 20f;

        audioMixer.SetFloat(parameter, decibels);
    }
}
