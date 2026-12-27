using UnityEngine;

public class CollectedItemVisual : MonoBehaviour
{
    [Header("Item Settings")]
    [SerializeField] private string itemID = "dolls";

    private void Start()
    {
        if (StoryInventory.Instance != null &&
            SaveManager.Instance != null &&
            StoryInventory.Instance.HasItem(itemID))
        {
            gameObject.SetActive(false);
        }
    }
}