using UnityEngine;

public class CollisionReporter : MonoBehaviour
{
    public GoalZone goalZone;

    void OnCollisionEnter(Collision collision) // reports collision
    {
        if (collision.gameObject.CompareTag("DeliveryObject"))
        {
            Debug.Log("Successful delivery!");

            goalZone.RegisterDelivery(collision.gameObject); //sends to register delivery
        }
    }
}