using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;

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

        Debug.Log(
            "Player spawned at: " + targetPoint.PointID
        );

        StoryLaunchData.SelectedSnapshot = null;
    }
}