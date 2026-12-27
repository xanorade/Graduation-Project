using System;
using System.Collections.Generic;

[Serializable]
public class PlayerProfileData
{
    public List<string> unlockedEndingIDs = new List<string>();

    public List<string> unlockedChapterIDs = new List<string>();
    public List<string> completedChapterIDs = new List<string>();

    public List<string> discoveredNodeIDs = new List<string>();

    public List<string> discoveredChoiceIDs = new List<string>();
}

[Serializable]
public class CurrentRunData
{
    public bool isRunActive;
    public bool isRunCompleted;

    public string currentChapterID;
    public string currentNodeID;

    public List<string> choices = new List<string>();

    public List<string> discoveredFlags = new List<string>();
}
