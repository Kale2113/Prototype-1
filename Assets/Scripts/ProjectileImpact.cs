using UnityEngine;
public class ProjectileImpact : MonoBehaviour
{
    [Header("Explosion Settings")]
    public ParticleSystem explosionEffect;
    [Range(0.1f, 5f)]
    public float explosionSize = 1f;
    void OnCollisionEnter(Collision collision)
    {
        Target target =
        collision.gameObject.GetComponent<Target>();
        if (target != null)
        {
            target.Hit();
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("DeliveryObject"))
        {
            if (explosionEffect != null)
            {
                ParticleSystem explosion = Instantiate(
                    explosionEffect,
                    collision.transform.position,
                    Quaternion.identity
                );

                explosion.transform.localScale =
                    Vector3.one * explosionSize;
            }

            GameManager.Instance.RegisterBarrelDestroyed();

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }


}