using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Level1()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void Level1_5()
    {
        SceneManager.LoadScene("Level 1.5");
    }
    public void Level2()
    {
        SceneManager.LoadScene("Level 2");
    }

    public void Back()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void ResetLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
