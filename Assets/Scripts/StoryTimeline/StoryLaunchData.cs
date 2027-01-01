using UnityEngine;

public static class StoryLaunchData
{
    public static StoryStateSnapshot SelectedSnapshot;
    public static StoryStateSnapshot ActiveCheckpointSnapshot;
    public static bool SkipWakeUpIntro;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        ClearAll();
    }

    public static void SetCheckpoint(StoryStateSnapshot snapshot)
    {
        ActiveCheckpointSnapshot = snapshot;
    }

    public static void ClearAll()
    {
        SelectedSnapshot = null;
        ActiveCheckpointSnapshot = null;
        SkipWakeUpIntro = false;
    }
}
