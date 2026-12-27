using UnityEngine;

[CreateAssetMenu(
    fileName = "StoryTimelineDatabase",
    menuName = "Story Timeline/Database"
)]
public class StoryTimelineDatabase : ScriptableObject
{
    [Header("Starting Point")]
    [SerializeField] private StoryNodeData startingNode;

    [Header("All Story Nodes")]
    [SerializeField] private StoryNodeData[] allNodes;

    public StoryNodeData StartingNode => startingNode;
    public StoryNodeData[] AllNodes => allNodes;
}
