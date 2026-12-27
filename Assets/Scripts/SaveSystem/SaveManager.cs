using System.IO;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private PlayerProfileData profileData;
    private CurrentRunData currentRunData;

    private string profilePath;
    private string currentRunPath;

    public PlayerProfileData ProfileData => profileData;
    public CurrentRunData CurrentRunData => currentRunData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        profilePath = Path.Combine(
            Application.persistentDataPath,
            "PlayerProfile.json"
        );
        Debug.Log("SAVE PATH: " + Application.persistentDataPath);

        currentRunPath = Path.Combine(
            Application.persistentDataPath,
            "CurrentRun.json"
        );

        LoadProfile();
        LoadCurrentRun();
    }

    // -------------------------
    // PROFILE
    // -------------------------

    private void LoadProfile()
    {
        if (File.Exists(profilePath))
        {
            string json = File.ReadAllText(profilePath);
            profileData = JsonUtility.FromJson<PlayerProfileData>(json);
        }

        if (profileData == null)
            profileData = new PlayerProfileData();

        if (profileData.unlockedEndingIDs == null)
            profileData.unlockedEndingIDs = new List<string>();

        if (profileData.unlockedChapterIDs == null)
            profileData.unlockedChapterIDs = new List<string>();

        if (profileData.completedChapterIDs == null)
            profileData.completedChapterIDs = new List<string>();

        if (profileData.discoveredNodeIDs == null)
            profileData.discoveredNodeIDs = new List<string>();

        if (profileData.discoveredChoiceIDs == null)
            profileData.discoveredChoiceIDs = new List<string>();

        SaveProfile();
    }

    public void SaveProfile()
    {
        string json = JsonUtility.ToJson(profileData, true);
        File.WriteAllText(profilePath, json);
    }

    // -------------------------
    // CURRENT RUN
    // -------------------------

    private void LoadCurrentRun()
    {
        if (File.Exists(currentRunPath))
        {
            string json = File.ReadAllText(currentRunPath);
            currentRunData = JsonUtility.FromJson<CurrentRunData>(json);
        }

        if (currentRunData == null)
            currentRunData = new CurrentRunData();

        if (currentRunData.choices == null)
            currentRunData.choices = new List<string>();

        if (currentRunData.discoveredFlags == null)
            currentRunData.discoveredFlags = new List<string>();

        SaveCurrentRun();
    }

    public void SaveCurrentRun()
    {
        string json = JsonUtility.ToJson(currentRunData, true);
        File.WriteAllText(currentRunPath, json);
    }

    // -------------------------
    // NEW GAME
    // -------------------------

    public void StartNewRun()
    {
        currentRunData = new CurrentRunData
        {
            isRunActive = true,
            isRunCompleted = false,
            currentChapterID = "chapter_01",
            currentNodeID = null
        };

        UnlockChapter("chapter_01");
        DiscoverNode("chapter_01");

        SaveCurrentRun();
    }

    // -------------------------
    // CHAPTER REPLAY
    // -------------------------

 
    // Eski kullanım için korunuyor.
    public bool ReplayChapter(string chapterID, string startNodeID)
    {
        return ReplayChapterInternal(
            chapterID,
            startNodeID,
            null
        );
    }

    // Snapshot ile bölüm başlatma.
    public bool ReplayChapter(StoryStateSnapshot snapshot)
    {
        if (snapshot == null)
        {
            Debug.LogError("StoryStateSnapshot is null!");
            return false;
        }

        if (string.IsNullOrEmpty(snapshot.chapterID))
        {
            Debug.LogError("Snapshot chapterID is empty!");
            return false;
        }

        if (string.IsNullOrEmpty(snapshot.startNodeID))
        {
            Debug.LogError("Snapshot startNodeID is empty!");
            return false;
        }

        return ReplayChapterInternal(
            snapshot.chapterID,
            snapshot.startNodeID,
            snapshot
        );
    }

    private bool ReplayChapterInternal(
        string chapterID,
        string startNodeID,
        StoryStateSnapshot snapshot)
    {
        if (string.IsNullOrEmpty(chapterID))
            return false;

        if (!IsChapterUnlocked(chapterID))
        {
            Debug.LogWarning("Chapter is locked: " + chapterID);

            // Snapshot üzerinden başlatılan keşfedilmiş rotalara izin ver.
            if (snapshot == null || !HasDiscoveredNode(snapshot.startNodeID))
                return false;
        }

        // Yeni aktif oynanış oluştur.
        currentRunData = new CurrentRunData
        {
            isRunActive = true,
            isRunCompleted = false,
            currentChapterID = chapterID,
            currentNodeID = startNodeID
        };

        // Snapshot varsa başlangıç durumunu yükle.
        if (snapshot != null)
        {
            if (snapshot.startingFlags != null)
            {
                foreach (string flag in snapshot.startingFlags)
                {
                    SetFlag(flag);
                }
            }

            if (snapshot.startingChoices != null)
            {
                foreach (string choice in snapshot.startingChoices)
                {
                    SetChoice(choice);
                }
            }
        }

        // Başlangıç bölümünü kalıcı olarak keşfet.
        DiscoverNode(startNodeID);

        SaveCurrentRun();

        Debug.Log("Chapter replay started: " + chapterID);

        return true;
    }

    public void SetCurrentNode(string nodeID)
    {
        if (string.IsNullOrEmpty(nodeID))
            return;

        currentRunData.currentNodeID = nodeID;
        SaveCurrentRun();
    }

    public void CompleteRun()
    {
        currentRunData.isRunActive = false;
        currentRunData.isRunCompleted = true;

        SaveCurrentRun();
    }

    // -------------------------
    // ENDINGS
    // -------------------------

    public bool IsEndingUnlocked(string endingID)
    {
        return profileData.unlockedEndingIDs.Contains(endingID);
    }

    public void UnlockEnding(string endingID)
    {
        if (string.IsNullOrEmpty(endingID))
            return;

        if (!IsEndingUnlocked(endingID))
        {
            profileData.unlockedEndingIDs.Add(endingID);
            SaveProfile();
        }
    }

    // -------------------------
    // CHAPTERS
    // -------------------------

    public bool IsChapterUnlocked(string chapterID)
    {
        return profileData.unlockedChapterIDs.Contains(chapterID);
    }

    public void UnlockChapter(string chapterID)
    {
        if (string.IsNullOrEmpty(chapterID))
            return;

        if (!IsChapterUnlocked(chapterID))
        {
            profileData.unlockedChapterIDs.Add(chapterID);
            SaveProfile();
        }
    }

    public void CompleteChapter(string chapterID)
    {
        if (string.IsNullOrEmpty(chapterID))
            return;

        if (!profileData.completedChapterIDs.Contains(chapterID))
        {
            profileData.completedChapterIDs.Add(chapterID);
            SaveProfile();
        }
    }

    public bool IsChapterCompleted(string chapterID)
    {
        return profileData.completedChapterIDs.Contains(chapterID);
    }

    // -------------------------
    // STORY NODES
    // -------------------------

    public void DiscoverNode(string nodeID)
    {
        if (string.IsNullOrEmpty(nodeID))
            return;

        if (!profileData.discoveredNodeIDs.Contains(nodeID))
        {
            profileData.discoveredNodeIDs.Add(nodeID);
            SaveProfile();
        }
    }

    public bool HasDiscoveredNode(string nodeID)
    {
        return profileData.discoveredNodeIDs.Contains(nodeID);
    }

    // -------------------------
    // DISCOVERED CHOICES
    // -------------------------

    public void DiscoverChoice(string choiceID)
    {
        if (string.IsNullOrEmpty(choiceID))
            return;

        if (!profileData.discoveredChoiceIDs.Contains(choiceID))
        {
            profileData.discoveredChoiceIDs.Add(choiceID);
            SaveProfile();
        }
    }

    public bool HasDiscoveredChoice(string choiceID)
    {
        return profileData.discoveredChoiceIDs.Contains(choiceID);
    }

    // -------------------------
    // STORY FLAGS
    // -------------------------

    public void SetFlag(string flagID)
    {
        if (string.IsNullOrEmpty(flagID))
            return;

        if (!currentRunData.discoveredFlags.Contains(flagID))
        {
            currentRunData.discoveredFlags.Add(flagID);
            SaveCurrentRun();
        }
    }

    public bool HasFlag(string flagID)
    {
        return currentRunData.discoveredFlags.Contains(flagID);
    }

    // -------------------------
    // STORY CHOICES
    // -------------------------

    public void SetChoice(string choiceID)
    {
        if (string.IsNullOrEmpty(choiceID))
            return;

        if (!currentRunData.choices.Contains(choiceID))
        {
            currentRunData.choices.Add(choiceID);
            SaveCurrentRun();
        }

        DiscoverChoice(choiceID);
    }

    public bool HasChoice(string choiceID)
    {
        return currentRunData.choices.Contains(choiceID);
    }
}
