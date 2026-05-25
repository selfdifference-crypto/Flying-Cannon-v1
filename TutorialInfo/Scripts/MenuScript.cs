using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject panelToToggle;
    {
        if(panelToToggle != null)
        {
            bool isActive = panelToToggle.activeSelf;
            panelToToggle.SetActive(!isActive);
        }
    }
    // 
    public void LoadScene ()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("Player has quit");
    }

    public GameObject panelToToggle;

    //enable loading Game scene

    public void NormalMode()
    {
        SceneManager.LoadScene(1);
    }
}
