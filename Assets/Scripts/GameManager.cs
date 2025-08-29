using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public GameObject PauseMenuMenu;

    [Header("General")]
    public bool IsPaused = false;
    public GameState CurrentGameState;

    public enum GameState
    {
        Normal,
        Won,
        Lost,
        Paused
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        PauseMenuMenu.SetActive(false);
        IsPaused = false;
    }

    public void Pause()
    {
        IsPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
        CurrentGameState = GameState.Paused;
        PauseMenuMenu.SetActive(true);
    }

    public void Settings()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        IsPaused = false;
    }

    public void LoadMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("Scene_MainMenu");
        //GameOverMenu.SetActive(false);
    }

    public void GameLostMenu()
    {
        IsPaused = true;
        CurrentGameState = GameState.Lost;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
        //GameOverMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void StartGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;

        SceneManager.LoadScene("Scene_Cliffside");
    }
}
