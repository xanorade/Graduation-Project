using UnityEngine;

public class StoryInventory : MonoBehaviour
{
    public static StoryInventory Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddItem(string itemID)
    {
        if (SaveManager.Instance == null)
        {
            Debug.LogError("SaveManager bulunamadı!");
            return;
        }

        SaveManager.Instance.SetFlag("item_" + itemID);
    }

    public void RemoveItem(string itemID)
    {
        Debug.LogWarning("RemoveItem henüz desteklenmiyor.");
    }

    public bool HasItem(string itemID)
    {
        if (SaveManager.Instance == null)
            return false;

        return SaveManager.Instance.HasFlag("item_" + itemID);
    }
}
