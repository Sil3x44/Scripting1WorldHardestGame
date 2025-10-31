using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void OnClickPlayButton()
    {
        SceneManager.LoadScene(0);

    }
    
    public void OnClickQuitButton()
    {
        Application.Quit();
    }
}
