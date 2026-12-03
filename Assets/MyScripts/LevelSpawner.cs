using UnityEngine;

public class LevelSpawner : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform firstRing;
    [SerializeField] private GameObject ringPrefab;
    [SerializeField] private GameObject starPrefab;
    [SerializeField] private GameObject colorSwitcherPrefab;
    [SerializeField] private float verticalSpacing = 9f;
    [SerializeField] private float switcherYOffset = 2f;
    [SerializeField] private float spawnAheadDistance = 20f;
    [SerializeField] private float destroyBehindDistance = 15f;

    private float nextSpawnY;
    private float spawnX;

    private void Start()
    {
        if (firstRing != null)
        {
            spawnX = firstRing.position.x;
            nextSpawnY = firstRing.position.y + verticalSpacing;
        }
        else if (player != null)
        {
            spawnX = player.position.x;
            nextSpawnY = player.position.y + verticalSpacing;
        }
        else
        {
            spawnX = 0f;
            nextSpawnY = verticalSpacing;
        }

        SpawnUpToCurrentHeight();
    }

    private void Update()
    {
        SpawnUpToCurrentHeight();
        CleanupOldObjects();
    }

    private void SpawnUpToCurrentHeight()
    {
        if (player == null || ringPrefab == null)
        {
            return;
        }

        while (nextSpawnY < player.position.y + spawnAheadDistance)
        {
            Vector3 spawnPos = new Vector3(spawnX, nextSpawnY, 0f);

            GameObject ring = Instantiate(ringPrefab, spawnPos, Quaternion.identity);
            ring.tag = "SpawnedObstacle";

            if (starPrefab != null)
            {
                GameObject star = Instantiate(starPrefab, spawnPos, Quaternion.identity);
                star.tag = "SpawnedObstacle";
            }

            if (colorSwitcherPrefab != null)
            {
                Vector3 switcherPos = new Vector3(spawnX, nextSpawnY + switcherYOffset, 0f);
                GameObject switcher = Instantiate(colorSwitcherPrefab, switcherPos, Quaternion.identity);
                switcher.tag = "SpawnedObstacle";
            }

            nextSpawnY += verticalSpacing;
        }
    }

    private void CleanupOldObjects()
    {
        if (player == null)
        {
            return;
        }

        float limitY = player.position.y - destroyBehindDistance;
        GameObject[] spawned = GameObject.FindGameObjectsWithTag("SpawnedObstacle");

        foreach (GameObject obj in spawned)
        {
            if (obj != null && obj.transform.position.y < limitY)
            {
                Destroy(obj);
            }
        }
    }
}