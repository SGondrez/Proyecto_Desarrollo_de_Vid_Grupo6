using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenuManager : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject pausePanel;
    public GameObject deathPanel;
    public PlayerHealth playerHealth;

    [Header("Configuracion")]
    public string mainMenuScene = "MainMenu";

    private bool isPaused = false;
    private bool isGameOver = false;

    void Start()
    {
        pausePanel.SetActive(false);
        deathPanel.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Update()
    {
        if (playerHealth != null && playerHealth.IsDead)
        {
            if (!isGameOver)
                ShowDeathScreen();

            return;
        }

        if (isGameOver)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isGameOver)
            return;

        isPaused = true;
        pausePanel.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        if (isGameOver)
            return;

        isPaused = false;
        pausePanel.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void ShowDeathScreen()
    {
        isGameOver = true;
        isPaused = false;

        pausePanel.SetActive(false);
        deathPanel.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(mainMenuScene);
    }
}