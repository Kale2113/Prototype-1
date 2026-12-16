using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    [Header("Core")]
    public GameObject core;
    public int maxDamage = 3;
    private int damage = 0;
    public Renderer coreRenderer;
    public Material gameOverMaterial;
    public Transform coreTransform;

    public int CurrentLives
    {
        get { return maxDamage - damage; }
    }
    public Light coreLight;

    public float firstBlinkInterval = 1.0f;
    public float secondBlinkInterval = 0.25f;

    [Header("UI")]
    public TMP_Text livesText;
    public TMP_Text loseText;
    public TMP_Text deliveryText;
    public TMP_Text winText;
    public Button nextLevel;
    public Button Main_Menu;
    public Button Try_Again;
    


    private Coroutine blinkCoroutine;
    private bool isGameOver = false;
    private SpawnManager spawnManager;

    [Header("Deflect Counter")] //for score
    public int deflects = 0;

   

    private bool hasWon = false; // win value

    private HashSet<int> processedDeliveries = new HashSet<int>(); // stores unique values to prevent delivery objects from being counted twice
    private Coroutine spawnCoroutine;

    public GameObject prefab; // barrel prefab
    public Transform[] spawnPoints; // spawn point array

    public float spawnRate = 1.0f; // spawn rate
    public float spawnSpeed = 1.0f; // spawn speed

    [Header("Warning Light")]
    public float blinkInterval = 0.2f; // blink warning interval
    public float blinkDuration = 1.0f; // how long warning blink lasts

    private float spawnTimer = 0f; //spawn timer
    private bool isSpawning = false; // spawning sequence check

    [Header("Win Timer")]
    public float winTime = 120f; // Settable timer in seconds

    private float remainingTime; // remaining time
    private bool timerRunning = false;
    public TMP_Text timerText;

    [Header("Explosion Effects")]
    public ParticleSystem coreHitExplosion;
    public ParticleSystem gameOverExplosion;

    [Header("Explosion Sizes")]
    public float coreExplosionSize = 1f;
    public float gameOverExplosionSize = 3f;

    void Start()
    {
        if (coreLight == null)
        {
            coreLight = GetComponent<Light>();
        }

        UpdateLivesUI();

        if (loseText != null)
        {
            loseText.gameObject.SetActive(false);
        }

        UpdateScoreUI(); // counter for deflect object

        if (winText != null)
        {
            winText.gameObject.SetActive(false); // hide victory text
        }

        if (nextLevel != null)
        {
            nextLevel.gameObject.SetActive(false);
        }

        if (Main_Menu != null)
        {
            Main_Menu.gameObject.SetActive(false);
        }

        if (Try_Again != null)
        {
            Try_Again.gameObject.SetActive(false);
        }

        remainingTime = winTime;
        timerRunning = true;

        spawnManager = FindFirstObjectByType<SpawnManager>();
    }

    private void Update()
    {
        UpdateTimer();

        if (isSpawning)
            return; /// check for spawn sequence

        spawnTimer += Time.deltaTime; //increase spawn time by second without frae rate interference

        if (spawnTimer >= spawnRate) // check of enough time has passed to begin another spawn sequence
        {
            spawnTimer -= spawnRate;
            spawnCoroutine = StartCoroutine(BlinkAndSpawn()); //resets spawn timer and starts spawning sequence
        }
    }

    void UpdateTimer() 
    {
        if (!timerRunning || isGameOver || hasWon)
            return;

        remainingTime -= Time.deltaTime;

        if(remainingTime <= 0f)
        {
            remainingTime = 0f;
            timerRunning = false;

            WinGame();
        }

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(remainingTime / 60);
            int seconds = Mathf.FloorToInt(remainingTime % 60);

            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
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
        if (isGameOver || hasWon)
        {
            isSpawning = false;
            yield break;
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

    public void RegisterDeflect(GameObject deliveryObject) // called by collission reporter to track dflected delivery objects
    {
        if (isGameOver || hasWon || deliveryObject == null)
            return;

        // Prevent counting the same object twice
        if (!processedDeliveries.Add(deliveryObject.GetInstanceID()))
            return;


        //deflects++;

        // UpdateScoreUI();
        AddScore(1);

        Debug.Log("Deflects: " + deflects);
    }

    void UpdateScoreUI() // update score from deflects
    {
        if (deliveryText != null)
        {
            deliveryText.text = "Score: " + deflects;
        }

    }

    public void RegisterBarrelDestroyed()
    {
        if (isGameOver || hasWon) return;

        AddScore(2);
    }

    public void RegisterTargetDestroyed()
    {
        if (isGameOver || hasWon)
            return;

        AddScore(2);
    }

    public void RegisterTargetExplosion()
    {
        if (isGameOver || hasWon)
            return;

        AddScore(3);
    }

    private void AddScore(int points)
    {
        deflects += points;

        UpdateScoreUI();

        Debug.Log("Score: " + deflects);
    }


    void WinGame()
    {
        if (hasWon || isGameOver)
            return;

        hasWon = true;
        timerRunning = false;

        StopSpawning();
        DestroyAllEnemies();
        DespawnAllBarrels();
        if (spawnManager != null)
        {
            spawnManager.StopSpawning();
        }

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "YOU WIN!";
        }

        if (nextLevel != null)
        {
            nextLevel.gameObject.SetActive(true);
        }

        if (Main_Menu != null)
        {
            Main_Menu.gameObject.SetActive(true);
        }

        if (Try_Again != null)
        {
            Try_Again.gameObject.SetActive(true);
        }

        Debug.Log("YOU WIN!");
    }

    public void StopSpawning()
    {
        isSpawning = false;

        // NEW: Stop the actual running spawning coroutine
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        // Destroy remaining delivery objects
        DespawnAllBarrels();

        Debug.Log("DELIVERY OBJECT SPAWNING STOPPED!");
    }

    public void HandleCoreDamage(Collider other)
    {
        if (isGameOver)
            return;

        if (!other.CompareTag("DeliveryObject"))
            return;

        Debug.Log("Core damaged");

        if (coreHitExplosion != null)
        {
            Instantiate(
                coreHitExplosion,
                other.transform.position,
                Quaternion.identity
            ).transform.localScale = Vector3.one * coreExplosionSize;
        }

        Destroy(other.gameObject);

        damage++;

        UpdateLivesUI();

        if (damage == 1)
        {
            StartBlinking(firstBlinkInterval);
        }
        else if (damage == 2)
        {
            StartBlinking(secondBlinkInterval);
        }

        if (damage >= maxDamage)
        {
            GameOver();
        }
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "CORE INTEGRITY: " + CurrentLives
                + " / " + maxDamage;
        }
    }

    void StartBlinking(float interval)
    {
        if (coreLight == null)
            return;

        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
        }

        blinkCoroutine = StartCoroutine(BlinkLight(interval));
    }

    IEnumerator BlinkLight(float interval)
    {
        while (true)
        {
            coreLight.enabled = !coreLight.enabled;
            yield return new WaitForSeconds(interval);
        }
    }

    public void GameOver()
    {
        isGameOver = true;

        if (gameOverExplosion != null && coreTransform != null)
        {
            Instantiate(
                gameOverExplosion,
                coreTransform.position,
                Quaternion.identity
            ).transform.localScale = Vector3.one * gameOverExplosionSize;
        }

        if (coreRenderer != null && gameOverMaterial != null)
        {
            coreRenderer.material = gameOverMaterial;
        }

        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }

        if (coreLight != null)
        {
            coreLight.enabled = true;
            coreLight.color = Color.red;
        }
        DespawnAllBarrels();
        StopSpawning();
        timerRunning = false;

        DestroyAllEnemies();
        if (spawnManager != null)
        {
            spawnManager.StopSpawning();
        }

        // Activate Game Over UI
        if (loseText != null)
        {
            loseText.gameObject.SetActive(true);
            loseText.text = "YOU LOSE :(";
        }

        // NEW: Activate buttons safely
        if (Main_Menu != null)
        {
            Main_Menu.gameObject.SetActive(true);
            Main_Menu.interactable = true;
        }

        if (Try_Again != null)
        {
            Try_Again.gameObject.SetActive(true);
            Try_Again.interactable = true;
        }


        Debug.Log("GAME OVER!");
    }

    public void DespawnAllBarrels()
    {
        GameObject[] barrels = GameObject.FindGameObjectsWithTag("DeliveryObject");

        foreach (GameObject barrel in barrels)
        {
            Destroy(barrel);
        }

        Debug.Log("All remaining barrels have been despawned.");
    }

    public void DestroyAllEnemies()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Target");

        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy);
        }
    }



}

