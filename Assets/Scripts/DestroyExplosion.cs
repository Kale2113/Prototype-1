using UnityEngine;

public class DestroyExplosion : MonoBehaviour
{
    private ParticleSystem particles;

    void Start()
    {
        particles = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        if (particles != null && !particles.IsAlive())
        {
            Destroy(gameObject);
        }
    }
}