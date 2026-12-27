using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("UI References")]
    [SerializeField] private GameObject storyTimelinePanel;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PlayGame()
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager bulunamadı!");
            return;
        }

        SaveManager.Instance.StartNewRun();

        StoryLaunchData.ClearAll();

        SceneManager.LoadScene(gameSceneName);
    }


    public void OpenStoryTimeline()
    {
        if (storyTimelinePanel != null)
            storyTimelinePanel.SetActive(true);
    }

    public void CloseStoryTimeline()
    {
        if (storyTimelinePanel != null)
            storyTimelinePanel.SetActive(false);
    }

    public void LaunchSnapshot(StoryStateSnapshot snapshot)
    {
        if (snapshot == null)
        {
            Debug.LogError("LaunchSnapshot: Snapshot eksik!");
            return;
        }

        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager bulunamadı!");
            return;
        }

        if (string.IsNullOrEmpty(snapshot.spawnPointID))
        {
            Debug.LogError("Snapshot Spawn Point ID boş!");
            return;
        }

        bool replayStarted = SaveManager.Instance.ReplayChapter(snapshot);

        if (!replayStarted)
        {
            Debug.LogError("Chapter replay başlatılamadı!");
            return;
        }

        StoryLaunchData.SelectedSnapshot = snapshot;
        StoryLaunchData.SetCheckpoint(snapshot);
        StoryLaunchData.SkipWakeUpIntro = true;

        SceneManager.LoadScene(gameSceneName);
    }

    public void ExitGame()
    {
        Debug.Log("Game Closed");
        Application.Quit();
    }
}
