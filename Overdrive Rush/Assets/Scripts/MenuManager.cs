using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public string menuSceneName = "MainMenu";
    public string raceSceneName = "RaceScene";
    public GameObject pausePanel;      

    bool paused = false;
    bool warned = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausePanel == null)
            {
                if (!warned)
                {
                    Debug.LogWarning("MenuManager: the Pause Panel field is empty, so Escape does nothing.");
                    warned = true;
                }
                return;
            }
            TogglePause();
        }
    }

    public void PlayGame()
    {
        ResumeEverything();
        SceneManager.LoadScene(raceSceneName);
    }

    public void RestartRace()
    {
        ResumeEverything();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        ResumeEverything();
        SceneManager.LoadScene(menuSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void TogglePause()
    {
        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;  
        if (pausePanel != null) pausePanel.SetActive(paused);
    }

    void ResumeEverything()
    {
        paused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}