using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject prefab;
    public Transform[] spawnPoints;

    public float spawnRate = 1.0f;
    public float spawnSpeed = 1.0f;

    [Header("Warning Light")]
    public float blinkInterval = 0.2f;
    public float blinkDuration = 1.0f;

    private float spawnTimer = 0f;
    private bool isSpawning = false;

    void Update() // start timers for spawning
    {
        if (isSpawning)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnRate)
        {
            spawnTimer -= spawnRate;
            StartCoroutine(BlinkAndSpawn());
        }
    }

    IEnumerator BlinkAndSpawn()
    {
        if (prefab == null || spawnPoints == null ||
            spawnPoints.Length == 0)
            yield break;

        isSpawning = true;

        int randomIndex = Random.Range(0, spawnPoints.Length); // chooses a spawner at random
        Transform selectedSpawner = spawnPoints[randomIndex];

        if (selectedSpawner == null)
        {
            isSpawning = false;
            yield break;
        }

        // Find a Light on the spawner or its children
        Light spawnerLight = selectedSpawner.GetComponentInChildren<Light>();

        if (spawnerLight != null)
        {
            bool originalState = spawnerLight.enabled;
            float elapsed = 0f;

            // Blink during the warning period
            while (elapsed < blinkDuration)
            {
                spawnerLight.enabled = !spawnerLight.enabled;

                yield return new WaitForSeconds(blinkInterval);

                elapsed += blinkInterval;
            }

            // Restore the light's original state
            spawnerLight.enabled = originalState;
        }

        // Spawn after the warning blink
        GameObject spawnedObject = Instantiate(
            prefab,
            selectedSpawner.position,
            selectedSpawner.rotation
        );

        Rigidbody rb = spawnedObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = selectedSpawner.forward * spawnSpeed;
        }

        isSpawning = false;
    }

   
}