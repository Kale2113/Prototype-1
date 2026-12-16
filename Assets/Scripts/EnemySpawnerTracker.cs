
using UnityEngine;

public class EnemySpawnerTracker : MonoBehaviour
{
    public SpawnManager spawnManager;

    private bool notified = false;

    void OnDestroy()
    {
        if (!notified && spawnManager != null)
        {
            notified = true;
            spawnManager.EnemyDestroyed();
        }
    }
}
