
using UnityEngine;
using System.Collections;
using TMPro;

public class CoreManager : MonoBehaviour
{
    [Header("Core Health")]
    public int maxDamage = 3;
    private int damage = 0;

    public int CurrentLives
    {
        get { return maxDamage - damage; }
    }

    [Header("Core Light")]
    public Light coreLight;

    public float firstBlinkInterval = 1.0f;
    public float secondBlinkInterval = 0.25f;

    [Header("Managers")]
    public SpawnManager spawnManager;

    [Header("UI")]
    public TMP_Text livesText;
    public TMP_Text loseText;

    private Coroutine blinkCoroutine;
    private bool isGameOver = false;

    void Start()
    {
        if (coreLight == null)
        {
            coreLight = GetComponentInChildren<Light>();
        }

        UpdateLivesUI();

        if (loseText != null)
        {
            loseText.gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isGameOver)
            return;

        if (!other.CompareTag("DeliveryObject"))
            return;

        Debug.Log("Core damaged");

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

    void GameOver()
    {
        isGameOver = true;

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

        Renderer coreRenderer = GetComponent<Renderer>();

        if (coreRenderer != null)
        {
            coreRenderer.material.color = Color.red;
        }

        if (spawnManager != null)
        {
            spawnManager.StopSpawning();
        }

        if (loseText != null)
        {
            loseText.gameObject.SetActive(true);
            loseText.text = "YOU LOSE :(";
        }

        Debug.Log("GAME OVER!");
    }
}
