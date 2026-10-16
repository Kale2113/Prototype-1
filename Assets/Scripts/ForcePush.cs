using UnityEngine;

public class ForcePush : MonoBehaviour
{
    [SerializeField] public float launchForce = 1.0f;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null)
        {
            DeliveryObject core = other.GetComponent<DeliveryObject>();

            rb.AddForce(transform.forward * launchForce, ForceMode.Impulse);

        }
    }
}
