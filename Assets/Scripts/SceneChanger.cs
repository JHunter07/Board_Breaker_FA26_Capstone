using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void playGame()
    {
        SceneManager.LoadSceneAsync(1);
        //"BoardBreaker" repace if needed
    }
    // public void readCreadts()
    // {
    //     SceneManager.LoadSceneAsync(0);
    //     //"Credit" place when done
    // }
    // public void optionsChange()
    // {
    //     SceneManager.LoadSceneAsync(0);
    //     //"Settings" place when done
    // }
    // public void leaveGame()
    // {
    //     SceneManager.LoadSceneAsync(0);
    //     //"goodbye" place when done
    // }

}
