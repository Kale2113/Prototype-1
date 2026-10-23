using UnityEngine;

public class spawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject prefab;
    public Transform spawnPoint;
    public Vector3 spawnVelocity = new Vector3 (0, 0, 0);
    public void SpawnPrefab()
    {
        if (prefab == null) return;

        Vector3 position = transform.position;

        GameObject spawnedObject = Instantiate(prefab, position, transform.rotation);



        Rigidbody rb = spawnedObject.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = spawnVelocity;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
