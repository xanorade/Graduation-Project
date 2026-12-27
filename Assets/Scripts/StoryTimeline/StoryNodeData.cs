using UnityEngine;

public enum StoryNodeType
{
    Chapter,
    Decision,
    Route,
    Ending
}

[CreateAssetMenu(
    fileName = "NewStoryNode",
    menuName = "Story Timeline/Story Node"
)]
public class StoryNodeData : ScriptableObject
{
    [Header("Node Identity")]
    [SerializeField] private string nodeID;
    [SerializeField] private string nodeTitle;

    [TextArea(2, 5)]
    [SerializeField] private string description;

    [Header("Node Type")]
    [SerializeField] private StoryNodeType nodeType;

    [Header("Visibility")]
    [SerializeField] private bool isSecret;

    [Header("Connections")]
    [SerializeField] private StoryNodeData[] nextNodes;

    [Header("Timeline Position")]
    [SerializeField] private Vector2 timelinePosition;

    [Header("Replay")]
    [SerializeField] private StoryStateSnapshot replaySnapshot;

    public string NodeID => nodeID;
    public string NodeTitle => nodeTitle;
    public string Description => description;
    public StoryNodeType NodeType => nodeType;
    public bool IsSecret => isSecret;
    public StoryNodeData[] NextNodes => nextNodes;
    public Vector2 TimelinePosition => timelinePosition;
    public StoryStateSnapshot ReplaySnapshot => replaySnapshot;
}
