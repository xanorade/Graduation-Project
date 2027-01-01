using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class StoryTimelineController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StoryTimelineDatabase database;
    [SerializeField] private GameObject nodePrefab;
    [SerializeField] private RectTransform timelineContent;
    [SerializeField] private RectTransform linesContainer;
    [SerializeField] private RectTransform nodesContainer;
    [SerializeField] private MainMenuController mainMenuController;

    [Header("Connection Settings")]
    [SerializeField] private Color discoveredConnectionColor = new Color32(0x5A, 0x5A, 0x62, 0xFF);
    [SerializeField] private Color lockedConnectionColor = new Color32(0x2E, 0x2E, 0x34, 0xFF);
    [SerializeField] private float connectionThickness = 3.5f;

    [Header("Card Palette")]
    [SerializeField] private Color chapterFillColor = new Color32(0x19, 0x1D, 0x24, 0xFF);
    [SerializeField] private Color chapterBorderColor = new Color32(0x4A, 0x55, 0x68, 0xFF);
    [SerializeField] private Color decisionFillColor = new Color32(0x22, 0x1D, 0x16, 0xFF);
    [SerializeField] private Color decisionBorderColor = new Color32(0x9C, 0x7E, 0x44, 0xFF);
    [SerializeField] private Color routeFillColor = new Color32(0x16, 0x1F, 0x1C, 0xFF);
    [SerializeField] private Color routeBorderColor = new Color32(0x4C, 0x6B, 0x61, 0xFF);
    [SerializeField] private Color endingFillColor = new Color32(0x26, 0x14, 0x18, 0xFF);
    [SerializeField] private Color endingBorderColor = new Color32(0x8F, 0x26, 0x32, 0xFF);
    [SerializeField] private Color lockedFillColor = new Color32(0x12, 0x12, 0x14, 0xFF);
    [SerializeField] private Color lockedBorderColor = new Color32(0x2B, 0x2B, 0x30, 0xFF);

    [Header("Text Palette")]
    [SerializeField] private Color titleTextColor = new Color32(0xEF, 0xEA, 0xE4, 0xFF);
    [SerializeField] private Color descriptionTextColor = new Color32(0xB5, 0xAF, 0xA8, 0xFF);
    [SerializeField] private Color statusTextColor = new Color32(0x8E, 0x8A, 0x84, 0xFF);
    [SerializeField] private Color lockedTextColor = new Color32(0x66, 0x66, 0x6E, 0xFF);

    private void OnEnable()
    {
        GenerateTimeline();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseTimeline();
        }
    }

    public void CloseTimeline()
    {
        if (mainMenuController != null)
            mainMenuController.CloseStoryTimeline();
        else
            gameObject.SetActive(false);
    }

    private void EnsureLayers()
    {
        if (linesContainer == null)
        {
            Transform existingLines = timelineContent.Find("LinesContainer");
            if (existingLines != null)
            {
                linesContainer = existingLines as RectTransform;
            }
            else
            {
                GameObject go = new GameObject("LinesContainer", typeof(RectTransform));
                go.transform.SetParent(timelineContent, false);
                linesContainer = go.GetComponent<RectTransform>();
            }
        }
        ConfigureStretchLayer(linesContainer);

        if (nodesContainer == null)
        {
            Transform existingNodes = timelineContent.Find("NodesContainer");
            if (existingNodes != null)
            {
                nodesContainer = existingNodes as RectTransform;
            }
            else
            {
                GameObject go = new GameObject("NodesContainer", typeof(RectTransform));
                go.transform.SetParent(timelineContent, false);
                nodesContainer = go.GetComponent<RectTransform>();
            }
        }
        ConfigureStretchLayer(nodesContainer);

        // Remove any stray direct children under timelineContent other than the two layer containers.
        for (int i = timelineContent.childCount - 1; i >= 0; i--)
        {
            Transform child = timelineContent.GetChild(i);
            if (child == linesContainer || child == nodesContainer)
                continue;

            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        // Strict layering: lines always behind nodes.
        linesContainer.SetSiblingIndex(0);
        nodesContainer.SetSiblingIndex(1);
    }

    private static void ConfigureStretchLayer(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
    }

    private static void ClearContainer(RectTransform container)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            GameObject child = container.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }
    }

    private void GenerateTimeline()
    {
        if (database == null || nodePrefab == null || timelineContent == null)
        {
            Debug.LogError("StoryTimelineController: References are missing!");
            return;
        }

        EnsureLayers();
        ClearContainer(linesContainer);
        ClearContainer(nodesContainer);

        // 1. Spawn all connection lines strictly inside LinesContainer (behind nodes).
        foreach (StoryNodeData node in database.AllNodes)
        {
            if (node == null || node.NextNodes == null)
                continue;

            if (node.IsSecret && !IsNodeDiscovered(node))
                continue;

            bool fromDiscovered = IsNodeDiscovered(node);

            foreach (StoryNodeData nextNode in node.NextNodes)
            {
                if (nextNode == null)
                    continue;

                if (nextNode.IsSecret && !IsNodeDiscovered(nextNode))
                    continue;

                bool lineDiscovered = fromDiscovered && IsNodeDiscovered(nextNode);
                CreateConnection(
                    node.TimelinePosition,
                    nextNode.TimelinePosition,
                    lineDiscovered ? discoveredConnectionColor : lockedConnectionColor
                );
            }
        }

        // 2. Spawn all node cards strictly inside NodesContainer (in front of lines).
        foreach (StoryNodeData nodeData in database.AllNodes)
        {
            if (nodeData == null)
                continue;

            if (nodeData.IsSecret && !IsNodeDiscovered(nodeData))
                continue;

            GameObject nodeObject = Instantiate(nodePrefab, nodesContainer);
            RectTransform rectTransform = nodeObject.GetComponent<RectTransform>();
            rectTransform.anchoredPosition = nodeData.TimelinePosition;

            bool isDiscovered = IsNodeDiscovered(nodeData);
            string nodeState = GetNodeState(nodeData);
            bool isLocked = nodeState == "LOCKED";

            GetNodeColors(nodeData.NodeType, isLocked, out Color fillColor, out Color borderColor);

            Image nodeImage = nodeObject.GetComponent<Image>();
            if (nodeImage != null)
            {
                nodeImage.color = fillColor;
            }

            Outline outline = nodeObject.GetComponent<Outline>();
            if (outline == null)
                outline = nodeObject.AddComponent<Outline>();

            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = false;

            TMP_Text[] texts = nodeObject.GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text text in texts)
            {
                switch (text.gameObject.name)
                {
                    case "NodeTitle":
                        text.text = nodeData.NodeTitle;
                        text.color = isLocked ? lockedTextColor : titleTextColor;
                        break;

                    case "NodeDescription":
                        text.text = nodeData.Description;
                        text.color = isLocked ? lockedTextColor : descriptionTextColor;
                        break;

                    case "NodeType":
                        text.text = nodeState;
                        text.color = isLocked ? lockedTextColor : statusTextColor;
                        break;
                }
            }

            Button nodeButton = nodeObject.GetComponent<Button>();
            if (nodeButton != null)
            {
                StoryStateSnapshot snapshot = nodeData.ReplaySnapshot;
                bool canReplay = isDiscovered && snapshot != null && mainMenuController != null;

                nodeButton.interactable = canReplay;

                if (canReplay)
                {
                    nodeButton.onClick.AddListener(() =>
                    {
                        Debug.Log("TIMELINE NODE CLICKED: " + snapshot.name);
                        mainMenuController.LaunchSnapshot(snapshot);
                    });
                }
                else if (isDiscovered && (snapshot == null || mainMenuController == null))
                {
                    Debug.LogWarning(
                        "Node click bağlantısı yapılamadı: " + nodeData.NodeID
                    );
                }
            }
        }

        Canvas.ForceUpdateCanvases();

        ScrollRect scrollRect = GetComponentInChildren<ScrollRect>();
        if (scrollRect != null)
            scrollRect.horizontalNormalizedPosition = 0f;
    }

    public void TestNodeClick()
    {
        Debug.Log("TIMELINE NODE CLICKED!");
    }

    private void CreateConnection(Vector2 startPosition, Vector2 endPosition, Color lineColor)
    {
        GameObject lineObject = new GameObject(
            "TimelineConnection",
            typeof(RectTransform),
            typeof(Image)
        );

        lineObject.transform.SetParent(linesContainer, false);

        RectTransform lineRect = lineObject.GetComponent<RectTransform>();
        Image lineImage = lineObject.GetComponent<Image>();

        lineImage.color = lineColor;
        lineImage.raycastTarget = false;

        Vector2 direction = endPosition - startPosition;
        float distance = direction.magnitude;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        lineRect.anchorMin = new Vector2(0.5f, 0.5f);
        lineRect.anchorMax = new Vector2(0.5f, 0.5f);
        lineRect.pivot = new Vector2(0.5f, 0.5f);

        lineRect.anchoredPosition = (startPosition + endPosition) / 2f;
        lineRect.sizeDelta = new Vector2(distance, connectionThickness);
        lineRect.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void GetNodeColors(StoryNodeType nodeType, bool isLocked, out Color fillColor, out Color borderColor)
    {
        if (isLocked)
        {
            fillColor = lockedFillColor;
            borderColor = lockedBorderColor;
            return;
        }

        switch (nodeType)
        {
            case StoryNodeType.Chapter:
                fillColor = chapterFillColor;
                borderColor = chapterBorderColor;
                break;

            case StoryNodeType.Decision:
                fillColor = decisionFillColor;
                borderColor = decisionBorderColor;
                break;

            case StoryNodeType.Route:
                fillColor = routeFillColor;
                borderColor = routeBorderColor;
                break;

            case StoryNodeType.Ending:
                fillColor = endingFillColor;
                borderColor = endingBorderColor;
                break;

            default:
                fillColor = lockedFillColor;
                borderColor = lockedBorderColor;
                break;
        }
    }

    private bool IsNodeDiscovered(StoryNodeData node)
    {
        if (SaveManager.Instance == null)
            return false;

        if (SaveManager.Instance.HasDiscoveredNode(node.NodeID))
            return true;

        if (node.NodeType == StoryNodeType.Ending)
            return SaveManager.Instance.IsEndingUnlocked(node.NodeID);

        return false;
    }

    private string GetNodeState(StoryNodeData node)
    {
        if (IsNodeDiscovered(node))
            return "DISCOVERED";

        if (SaveManager.Instance == null)
            return "LOCKED";

        switch (node.NodeType)
        {
            case StoryNodeType.Chapter:
                return SaveManager.Instance.IsChapterUnlocked(node.NodeID)
                    ? "UNLOCKED" : "LOCKED";

            case StoryNodeType.Ending:
                return SaveManager.Instance.IsEndingUnlocked(node.NodeID)
                    ? "UNLOCKED" : "LOCKED";

            default:
                return "LOCKED";
        }
    }
}
