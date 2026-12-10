using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Play()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void LevelSelect()
    {
        SceneManager.LoadScene("Level Select");
    }

    public void Endless()
    {
        SceneManager.LoadScene("Endless");
    }

    public void Credits()
    {
        SceneManager.LoadScene("Credits");
    }
}
