
using UnityEngine;
using System.Collections;

public class CoreManager : MonoBehaviour
{
    private int damage = 0;

    public int maxDamage = 3;
    public Light coreLight;
    public SpawnManager spawnManager;

    public float firstBlinkInterval = 1.0f; // first hit blinking
    public float secondBlinkInterval = 0.25f; // second hit blinking

    private Coroutine blinkCoroutine;

    void Start()
    {
        // Find a Light on this object or one of its children
        if (coreLight == null)
        {
            coreLight = GetComponentInChildren<Light>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("DeliveryObject")) // checks for barrel tag
            return;

        Debug.Log("Core damaged");

        Destroy(other.gameObject);

        damage++;

        if (damage == 1)
        {
            StartBlinking(firstBlinkInterval);
        }
        else if (damage == 2)
        {
            StartBlinking(secondBlinkInterval);
        }
        else if (damage >= maxDamage)
        {
            GameOver();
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
        //stop the blinking
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
        // switch  light color to red
        if (coreLight != null)
        {
            coreLight.enabled = true;
            coreLight.color = Color.red;
        }
        // switch material color to red
        Renderer coreRenderer = GetComponent<Renderer>();

        if (coreRenderer != null)
        {
            coreRenderer.material.color = Color.red;
        }
        // disable spawn on core destruction
        if (spawnManager != null)
        {
            spawnManager.enabled = false;
        }

        Debug.Log("Game over");
    }
}
