using UnityEngine;

[CreateAssetMenu(
    fileName = "SO_StoryStateSnapshot",
    menuName = "Story Timeline/Story State Snapshot"
)]
public class StoryStateSnapshot : ScriptableObject
{
    [Header("Starting Point")]
    public string chapterID;
    public string startNodeID;
    public string spawnPointID;

    [Header("Story Flags")]
    public string[] startingFlags;

    [Header("Story Choices")]
    public string[] startingChoices;
}