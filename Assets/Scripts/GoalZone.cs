
using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class GoalZone : MonoBehaviour
{
    [Header("Delivery Counter")]
    public int deliveries = 0;
    public int deliveriesToWin = 10;

    [Header("UI")]
    public TMP_Text deliveryText;
    public TMP_Text winText;

    [Header("Managers")]
    public SpawnManager spawnManager;

    private bool hasWon = false; // win value

    private HashSet<int> processedDeliveries = new HashSet<int>(); // stores unique values to prevent delivery objects from being counted twice

    void Start()
    {
        UpdateDeliveryUI(); // counter for deilvery object

        if (winText != null)
        {
            winText.gameObject.SetActive(false); // hide victory text
        }
    }
    public void RegisterDelivery(GameObject deliveryObject) // called by collission reporter to track dflected delivery objects
    {
        if (hasWon || deliveryObject == null)
            return;

        // Prevent counting the same object twice
        if (!processedDeliveries.Add(deliveryObject.GetInstanceID()))
            return;

        Destroy(deliveryObject);

        deliveries++;

        UpdateDeliveryUI();

        Debug.Log("Deliveries: " + deliveries);

        if (deliveries >= deliveriesToWin)
        {
            WinGame();
        }
    }
   

    void UpdateDeliveryUI() // update score
    {
        if (deliveryText != null)
        {
            deliveryText.text = "Deflected: " + deliveries
                + " / " + deliveriesToWin;
        }
    }

    void WinGame() // win method
    {
        hasWon = true;

        if (spawnManager != null)
        {
            spawnManager.StopSpawning();
        }

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "YOU WIN!";
        }

        Debug.Log("YOU WIN!");
    }
}
