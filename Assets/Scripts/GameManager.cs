using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public GameObject GameOverMenu;
    public GameObject GameWonMenu;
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

    void Update()
    {
        if (Input.GetKeyDown("escape"))
        {
            Cursor.lockState = CursorLockMode.None;
            Pause();
        }
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        IsPaused = false;
        PauseMenuMenu.SetActive(false);
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        CurrentGameState = GameState.Paused;
        IsPaused = true;
        PauseMenuMenu.SetActive(true);
    }

    public void LoadMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("Menu");
        GameOverMenu.SetActive(false);
    }

    public void GameLostMenu()
    {
        IsPaused = true;
        CurrentGameState = GameState.Lost;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
        GameOverMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
