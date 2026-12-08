using UnityEngine;

public class ForcePush : MonoBehaviour
{
    [SerializeField] public float launchForce = 1.0f; // launch force

    private void OnTriggerEnter(Collider other) // if it hits a delivery object launches it in the direction player faces
    {
        if (other.CompareTag("DeliveryObject"))
        {


            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(transform.forward * launchForce, ForceMode.Impulse);

            }
            int barrelID = other.gameObject.GetInstanceID();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterDeflect(other.gameObject);
            }
        }
    }
}
