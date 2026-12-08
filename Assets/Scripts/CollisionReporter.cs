using UnityEngine;

public class CollisionReporter : MonoBehaviour
{
    public GameManager GameManager;

    void OnCollisionEnter(Collision collision) // reports collision
    {
        if (collision.gameObject.CompareTag("DeliveryObject"))
        {
            Debug.Log("hit wall");

            Destroy(collision.gameObject);
        }
    }
}