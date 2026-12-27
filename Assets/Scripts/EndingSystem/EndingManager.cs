using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance { get; private set; }

    [Header("Scene Settings")]
    [SerializeField] private string titleSceneName = "TitleScreen";

    [Header("Testing")]
    [SerializeField] private EndingData testEnding;

    private bool endingCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void CompleteEnding(EndingData endingData)
    {
        if (endingCompleted)
            return;

        if (endingData == null)
        {
            Debug.LogError("EndingData bulunamadı!");
            return;
        }

        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager bulunamadı!");
            return;
        }

        if (string.IsNullOrEmpty(endingData.EndingID))
        {
            Debug.LogError("Ending ID boş olamaz!");
            return;
        }

        endingCompleted = true;

        SaveManager.Instance.UnlockEnding(endingData.EndingID);
        SaveManager.Instance.CompleteRun();

        Debug.Log(
            "Ending completed: " + endingData.EndingName
        );

        SceneManager.LoadScene(titleSceneName);
    }

    public void TestEnding()
    {
        CompleteEnding(testEnding);
    }
}