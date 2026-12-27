using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawnManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;

    [Header("World State References (Optional)")]
    [SerializeField] private GameObject redLightsObject;
    [SerializeField] private GameObject momObject;
    [SerializeField] private ToiletInteractable toiletInteractable;
    [SerializeField] private BathroomExitTrigger bathroomExitTrigger;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerUI playerUI;

    private void Start()
    {
        SpawnPlayer();
    }

    private void SpawnPlayer()
    {
        StoryStateSnapshot snapshot = StoryLaunchData.SelectedSnapshot;

        // Normal New Game başlangıcıysa özel spawn uygulama.
        if (snapshot == null)
            return;

        if (player == null)
        {
            Debug.LogError("PlayerSpawnManager: Player referansı eksik!");
            return;
        }

        ResolveWorldReferences();

        StoryPoint[] storyPoints = FindObjectsByType<StoryPoint>(FindObjectsSortMode.None);

        StoryPoint targetPoint = null;

        foreach (StoryPoint point in storyPoints)
        {
            if (point.PointID == snapshot.spawnPointID)
            {
                targetPoint = point;
                break;
            }
        }

        if (targetPoint == null)
        {
            Debug.LogError(
                "PlayerSpawnManager: StoryPoint bulunamadı: "
                + snapshot.spawnPointID
            );
            return;
        }

        CharacterController characterController =
            player.GetComponent<CharacterController>();

        if (characterController != null)
            characterController.enabled = false;

        player.SetPositionAndRotation(
            targetPoint.transform.position,
            targetPoint.transform.rotation
        );

        if (characterController != null)
            characterController.enabled = true;

        ApplyWorldState(snapshot);

        Debug.Log(
            "Player spawned at: " + targetPoint.PointID
        );

        StoryLaunchData.SelectedSnapshot = null;
    }

    private void ResolveWorldReferences()
    {
        if (momObject == null)
        {
            MomChase momChase = FindFirstObjectByType<MomChase>(
                FindObjectsInactive.Include
            );
            if (momChase != null)
                momObject = momChase.gameObject;
        }

        if (redLightsObject == null)
        {
            redLightsObject = FindSceneObjectByName("redlights");
        }

        if (toiletInteractable == null)
        {
            toiletInteractable = FindFirstObjectByType<ToiletInteractable>(
                FindObjectsInactive.Include
            );
        }

        if (bathroomExitTrigger == null)
        {
            bathroomExitTrigger = FindFirstObjectByType<BathroomExitTrigger>(
                FindObjectsInactive.Include
            );
        }

        if (playerController == null)
        {
            if (player != null)
                playerController = player.GetComponent<PlayerController>();

            if (playerController == null)
            {
                playerController = FindFirstObjectByType<PlayerController>(
                    FindObjectsInactive.Include
                );
            }
        }

        if (playerUI == null)
        {
            if (player != null)
                playerUI = player.GetComponent<PlayerUI>();

            if (playerUI == null)
            {
                playerUI = FindFirstObjectByType<PlayerUI>(
                    FindObjectsInactive.Include
                );
            }
        }
    }

    private void ApplyWorldState(StoryStateSnapshot snapshot)
    {
        if (redLightsObject != null)
            redLightsObject.SetActive(snapshot.redLightsActive);

        if (momObject != null)
            momObject.SetActive(snapshot.momActive);

        if (snapshot.sprintUnlocked)
        {
            if (playerController != null)
                playerController.UnlockSprint();

            if (playerUI != null)
                playerUI.ShowStaminaUI();
        }

        if (snapshot.toiletAlreadyUsed)
        {
            if (toiletInteractable != null)
                toiletInteractable.ForceSetUsed();

            if (bathroomExitTrigger != null)
                bathroomExitTrigger.ForceSetTriggered();
        }
    }

    private GameObject FindSceneObjectByName(string targetName)
    {
        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.isLoaded)
            return null;

        foreach (GameObject root in activeScene.GetRootGameObjects())
        {
            Transform found = FindTransformByName(root.transform, targetName);
            if (found != null)
                return found.gameObject;
        }

        return null;
    }

    private Transform FindTransformByName(Transform current, string targetName)
    {
        if (current.name == targetName)
            return current;

        for (int i = 0; i < current.childCount; i++)
        {
            Transform found = FindTransformByName(current.GetChild(i), targetName);
            if (found != null)
                return found;
        }

        return null;
    }
}