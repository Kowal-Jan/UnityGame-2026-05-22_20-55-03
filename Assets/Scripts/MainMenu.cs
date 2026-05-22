using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject levelPanel;

    public void OpenLevelPanel()
    {
        mainPanel.SetActive(false);
        levelPanel.SetActive(true);
    }

    public void CloseLevelPanel()
    {
        levelPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void LoadLevel1()
    {
        SceneManager.LoadScene("lvl1");
    }

    public void LoadLevel2()
    {
        SceneManager.LoadScene("lvl2");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}