using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StoryTimelineController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StoryTimelineDatabase database;
    [SerializeField] private GameObject nodePrefab;
    [SerializeField] private RectTransform timelineContent;

    [Header("Connection Settings")]
    [SerializeField]
    private Color connectionColor =
        new Color(0.65f, 0.65f, 0.65f, 0.8f);

    [SerializeField] private float connectionThickness = 5f;
    [SerializeField] private MainMenuController mainMenuController;

    private void OnEnable()
    {
        GenerateTimeline();
    }

    private void GenerateTimeline()
    {
        if (database == null || nodePrefab == null || timelineContent == null)
        {
            Debug.LogError("StoryTimelineController: References are missing!");
            return;
        }

        // Önce eski oluşturulan objeleri temizle.
        for (int i = timelineContent.childCount - 1; i >= 0; i--)
        {
            GameObject child = timelineContent.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }

        // 1. Önce bağlantı çizgilerini oluştur.
        foreach (StoryNodeData node in database.AllNodes)
        {
            if (node == null || node.NextNodes == null)
                continue;

            foreach (StoryNodeData nextNode in node.NextNodes)
            {
                if (nextNode == null)
                    continue;

                CreateConnection(
                    node.TimelinePosition,
                    nextNode.TimelinePosition
                );
            }
        }

        // 2. Daha sonra node kutularını oluştur.
        foreach (StoryNodeData nodeData in database.AllNodes)
        {
            if (nodeData == null)
                continue;

            // Keşfedilmemiş gizli node'ları gösterme.
            if (nodeData.IsSecret && !IsNodeDiscovered(nodeData))
                continue;

            GameObject nodeObject = Instantiate(nodePrefab, timelineContent);

            string nodeState = GetNodeState(nodeData);

            Image nodeImage = nodeObject.GetComponent<Image>();

            if (nodeImage != null)
            {
                Color nodeColor = GetNodeColor(nodeData.NodeType);

                if (nodeState == "LOCKED")
                    nodeColor.a = 0.35f;
                else if (nodeState == "UNLOCKED")
                    nodeColor.a = 0.70f;

                nodeImage.color = nodeColor;
            }

            RectTransform rectTransform =
                nodeObject.GetComponent<RectTransform>();

            rectTransform.anchoredPosition = nodeData.TimelinePosition;

            TMP_Text[] texts = nodeObject.GetComponentsInChildren<TMP_Text>();

            foreach (TMP_Text text in texts)
            {
                switch (text.gameObject.name)
                {
                    case "NodeTitle":
                        text.text = nodeData.NodeTitle;
                        break;

                    case "NodeDescription":
                        text.text = nodeData.Description;
                        break;

                    case "NodeType":
                        text.text = nodeData.NodeType.ToString().ToUpper()
                            + " • " + nodeState;
                        break;
                }
            }

            Button nodeButton = nodeObject.GetComponent<Button>();

            if (nodeButton != null)
            {
                StoryStateSnapshot snapshot = nodeData.ReplaySnapshot;
                bool isDiscovered = IsNodeDiscovered(nodeData);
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

        // Başlangıçta timeline en solda olsun.
        Canvas.ForceUpdateCanvases();

        ScrollRect scrollRect = GetComponentInChildren<ScrollRect>();

        if (scrollRect != null)
            scrollRect.horizontalNormalizedPosition = 0f;
    }

    public void TestNodeClick()
    {
        Debug.Log("TIMELINE NODE CLICKED!");
    }

    private void CreateConnection(Vector2 startPosition, Vector2 endPosition)
    {
        GameObject lineObject = new GameObject(
            "TimelineConnection",
            typeof(RectTransform),
            typeof(Image)
        );

        lineObject.transform.SetParent(timelineContent, false);

        RectTransform lineRect =
            lineObject.GetComponent<RectTransform>();

        Image lineImage = lineObject.GetComponent<Image>();

        lineImage.color = connectionColor;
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
    private Color GetNodeColor(StoryNodeType nodeType)
    {
        switch (nodeType)
        {
            case StoryNodeType.Chapter:
                return new Color32(52, 70, 94, 255);

            case StoryNodeType.Decision:
                return new Color32(128, 96, 43, 255);

            case StoryNodeType.Route:
                return new Color32(54, 91, 80, 255);

            case StoryNodeType.Ending:
                return new Color32(113, 61, 72, 255);

            default:
                return Color.gray;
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
