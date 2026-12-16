using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Target : MonoBehaviour
{
    public int health = 2;
    public Slider healthBar;

    public ParticleSystem deathExplosion;
    public float explosionSize = 1.5f;
    public void Hit()
    {
        health--;
        Debug.Log("Target hit! Health: " + health);

        if (healthBar != null)
        {
            healthBar.value = health;
        }


        if (health <= 0)
        {
            GameManager.Instance.RegisterTargetDestroyed();

            if (deathExplosion != null)
            {
                ParticleSystem explosion = Instantiate(
                    deathExplosion,
                    transform.position,
                    Quaternion.identity
                );

                explosion.transform.localScale =
                    Vector3.one * explosionSize;
            }



            if (healthBar != null)
            {
                healthBar.gameObject.SetActive(false);
            }


            Destroy(gameObject);

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Transform current = other.transform;

        while (current != null)
        {
            if (current.CompareTag("Player"))
            {
                Debug.Log("Player touched enemy! Game Over!");

                GameManager.Instance.GameOver();

                return;
            }

            current = current.parent;
        }
    }
}
