
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject enemyPrefab;
    public int maxEnemies = 5;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;
    public Light[] warningLights;

    [Header("Random Spawn Timing")]
    public float minDelay = 2f;
    public float maxDelay = 7f;

    [Header("Warning Light")]
    public float blinkDuration = 2f;
    public float blinkInterval = 0.25f;

    [Header("Enemy Spawn Timing")]
    public float spawnInterval = 5f;

    private int currentEnemies = 0;
    private int lastSpawnIndex = -1;

    private bool spawningActive = false;
    private bool isSpawning = false;

    private Coroutine spawnCoroutine;

    void Start()
    {
        StartSpawning();
    }

    public void StartSpawning()
    {
        if (spawningActive)
            return;

        spawningActive = true;

        spawnCoroutine = StartCoroutine(SpawnSequence());
    }

    IEnumerator SpawnSequence()
    {
        while (spawningActive)
        {
            // Wait for a random delay
            float delay = Random.Range(minDelay, maxDelay);

            yield return new WaitForSeconds(delay);

            if (!spawningActive)
                yield break;

            // Wait if maximum enemies reached
            if (currentEnemies >= maxEnemies)
                continue;

            if (spawnPoints == null || spawnPoints.Length == 0)
                yield break;

            // Find available spawn points
            List<int> availablePoints = new List<int>();

            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (spawnPoints[i] != null && i != lastSpawnIndex)
                {
                    availablePoints.Add(i);
                }
            }

            if (availablePoints.Count == 0)
                continue;

            // Randomly select spawn point
            int randomChoice = Random.Range(
                0, availablePoints.Count
            );

            int selectedIndex = availablePoints[randomChoice];

            Transform selectedSpawner = spawnPoints[selectedIndex];

            lastSpawnIndex = selectedIndex;

            isSpawning = true;

            // Get corresponding warning light
            Light spawnerLight = null;

            if (warningLights != null &&
                selectedIndex < warningLights.Length)
            {
                spawnerLight = warningLights[selectedIndex];
            }

            // Blink warning light
            if (spawnerLight != null)
            {
                bool originalState = spawnerLight.enabled;
                float elapsed = 0f;

                while (elapsed < blinkDuration && spawningActive)
                {
                    spawnerLight.enabled = !spawnerLight.enabled;

                    yield return new WaitForSeconds(blinkInterval);

                    elapsed += blinkInterval;
                }

                spawnerLight.enabled = originalState;
            }
            else
            {
                yield return new WaitForSeconds(blinkDuration);
            }

            if (!spawningActive || currentEnemies >= maxEnemies)
            {
                isSpawning = false;
                continue;
            }

            // Validate NavMesh position
            NavMeshHit hit;

            if (!NavMesh.SamplePosition(
                selectedSpawner.position,
                out hit,
                2f,
                NavMesh.AllAreas))
            {
                Debug.LogWarning("Spawn point is not on NavMesh!");

                isSpawning = false;
                continue;
            }

            // Spawn enemy
            GameObject spawnedEnemy = Instantiate(
                enemyPrefab,
                hit.position,
                selectedSpawner.rotation
            );

            currentEnemies++;

            // Add tracking component
            EnemySpawnerTracker tracker =
                spawnedEnemy.AddComponent<EnemySpawnerTracker>();

            tracker.spawnManager = this;

            Debug.Log("Enemy spawned. Active enemies: " + currentEnemies);

            isSpawning = false;

            // Additional delay between spawn sequences
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    public void EnemyDestroyed()
    {
        currentEnemies = Mathf.Max(0, currentEnemies - 1);

        Debug.Log("Enemy destroyed. Active enemies: " + currentEnemies);
    }

    public void StopSpawning()
    {
        spawningActive = false;

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        isSpawning = false;

        // Restore warning lights
        if (warningLights != null)
        {
            foreach (Light warningLight in warningLights)
            {
                if (warningLight != null)
                    warningLight.enabled = false;
            }
        }
    }
}
