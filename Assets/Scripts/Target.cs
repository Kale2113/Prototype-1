using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Target : MonoBehaviour
{
    public int health = 3;
    public Slider healthBar;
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
            Destroy(gameObject);
            healthBar.gameObject.SetActive(false);
        }
    }
}