using UnityEngine;

public class DeliveryObject : MonoBehaviour // for when delivery objects had a respawn point could lowkey get rid of this but would need to remake force push
{
    public Transform resetPoint;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void ResetDelivery()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = resetPoint.position;
        rb.rotation = resetPoint.rotation;
    }
}

