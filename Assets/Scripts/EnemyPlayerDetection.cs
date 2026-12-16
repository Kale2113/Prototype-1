using UnityEngine;

public class EnemyPlayerDetection : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Transform current = other.transform;

        while (current != null)
        {
            if (current.CompareTag("Player"))
            {
                Debug.Log("Player caught!");

                GameManager.Instance.GameOver();
                return;
            }

            current = current.parent;
        }
    }
}