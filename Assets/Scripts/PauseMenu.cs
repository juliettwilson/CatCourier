using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    bool isPaused = false;
    public static bool paused = false; // hit stop checks this

    void Start()
    {
        pausePanel.SetActive(false);
        paused = false;
        Time.timeScale = 1f;
    }

    void Update()
    {
        // Esc for testing on the laptop
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetPaused(!isPaused);
        }
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;
        PauseMenu.paused = paused;
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f; // time stops
        if (AudioManager.instance != null) AudioManager.instance.SetPaused(paused);
    }

    public void Pause()
    {
        SetPaused(true);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        PlayerHealth.tries++; // restart counts as a new try
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
