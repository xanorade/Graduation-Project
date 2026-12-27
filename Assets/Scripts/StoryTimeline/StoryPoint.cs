
using UnityEngine;

public enum StoryPointType
{
    Decision,
    Consequence,
    Event,
    ChapterStart
}

public class StoryPoint : MonoBehaviour
{
    [Header("Story Point Settings")]
    [SerializeField] private string pointID;
    [SerializeField] private string nodeID;
    [SerializeField] private StoryPointType pointType;

    public string PointID => pointID;
    public string NodeID => nodeID;
    public StoryPointType PointType => pointType;

    public Transform PointTransform => transform;
}
