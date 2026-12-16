using UnityEngine;

public class CoreTrigger : MonoBehaviour
{
    public GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("CORE COLLISION DETECTED: " + other.name);

        if (gameManager != null)
        {
            gameManager.HandleCoreDamage(other);
        }
        else
        {
            Debug.LogError("CoreTrigger: GameManager not assigned!");
        }

        
    }
}
