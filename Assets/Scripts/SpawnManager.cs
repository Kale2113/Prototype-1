using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject prefab;
    public Transform[] spawnPoints;

    public float spawnRate = 1.0f; // spawn rate
    public float spawnSpeed = 1.0f; // spawn speed

    [Header("Warning Light")]
    public float blinkInterval = 0.2f; // blink warning interval
    public float blinkDuration = 1.0f; // how long warning blink lasts

    private float spawnTimer = 0f; //spawn timer
    private bool isSpawning = false; // spawning sequence check

    void Update() // start timers for spawning
    {
        if (isSpawning)
            return; /// check for spawn sequence

        spawnTimer += Time.deltaTime; //increase spawn time by second without frae rate interference

        if (spawnTimer >= spawnRate) // check of enough time has passed to begin another spawn sequence
        {
            spawnTimer -= spawnRate;
            StartCoroutine(BlinkAndSpawn()); //resets spawn timer and starts spawning sequence
        }
    }

    IEnumerator BlinkAndSpawn()
    {
        if (prefab == null || spawnPoints == null || // checks for assigned prefab, spawnpoints array assigned and at least one spawn in array
            spawnPoints.Length == 0)
            yield break; // exit coroutine if true

        isSpawning = true; // tells update that a spawn sequence is underway

        int randomIndex = Random.Range(0, spawnPoints.Length); // chooses a spawner at random
        Transform selectedSpawner = spawnPoints[randomIndex]; // retrives transform of selected spawner

        if (selectedSpawner == null)
        {
            isSpawning = false;
            yield break; // check if spawner exists
        }

        // Find a Light on the spawner or its children
        Light spawnerLight = selectedSpawner.GetComponentInChildren<Light>();

        if (spawnerLight != null)
        {
            bool originalState = spawnerLight.enabled; // checks and saves state of light found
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

        isSpawning = false; // tells update no longer doing spawn sequence
    }

    public void StopSpawning() // stop spawning when game end condition reached
    {
        isSpawning = false;
        StopAllCoroutines();
        enabled = false;
    }

   
}