using UnityEngine;

public class ForcePush : MonoBehaviour
{
    [SerializeField] public float launchForce = 1.0f; // launch force

    private void OnTriggerEnter(Collider other) // if it hits a delivery object launches it in the direction player faces
    {
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null)
        {
            DeliveryObject core = other.GetComponent<DeliveryObject>();

            rb.AddForce(transform.forward * launchForce, ForceMode.Impulse);

        }
    }
}
