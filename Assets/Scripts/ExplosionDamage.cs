using UnityEngine;

public class ExplosionDamage : MonoBehaviour
{
    [Header("Chain Explosion Settings")]
    public ParticleSystem explosionEffect;
    public float explosionSize = 1f;

    void OnParticleCollision(GameObject other)
    {
        if (other.CompareTag("Target"))
        {
            Destroy(other);
        }

        if (other.CompareTag("DeliveryObject"))
        {
            // Spawn another explosion
            if (explosionEffect != null)
            {
                ParticleSystem newExplosion = Instantiate(
                    explosionEffect,
                    other.transform.position,
                    Quaternion.identity
                );

                newExplosion.transform.localScale =
                    Vector3.one * explosionSize;
            }

            // Destroy the barrel
            Destroy(other);
        }
    }
}

