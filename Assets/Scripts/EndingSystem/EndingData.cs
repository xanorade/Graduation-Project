using UnityEngine;

[CreateAssetMenu(
    fileName = "NewEnding",
    menuName = "Horror Game/Ending Data"
)]
public class EndingData : ScriptableObject
{
    [Header("Ending Information")]
    [SerializeField] private string endingID;
    [SerializeField] private string endingName;

    [TextArea(3, 6)]
    [SerializeField] private string description;

    [Header("Gallery")]
    [SerializeField] private Sprite endingImage;

    [Header("Ending Music")]
    public AudioClip endingMusic;
    [Range(0f, 1f)] public float musicVolume = 0.75f;
    public bool loopMusic = true;

    public string EndingID => endingID;
    public string EndingName => endingName;
    public string Description => description;
    public Sprite EndingImage => endingImage;
}