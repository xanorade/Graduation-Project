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

    [Header("World State")]
    public bool redLightsActive = false;
    public bool momActive = false;
    public bool sprintUnlocked = false;
    public bool toiletAlreadyUsed = false;
}