using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void GameOver()
    {
        SceneManager.LoadSceneAsync(3);
    }
    public void MainMenu()
    {
        SceneManager.LoadSceneAsync(0);

    }
    public void Credits()
    {
        SceneManager.LoadSceneAsync(4);
    }
    public void ExitGame()
    {
        Application.Quit();
    }



}
