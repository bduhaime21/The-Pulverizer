using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [Header("References")]
    public GameObject PauseMenuMenu;

    [Header("General")]
    public bool IsPaused = false;
    public GameState CurrentGameState;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public enum GameState
    {
        Normal,
        Won,
        Lost,
        Paused
    }

    public void StartGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;

        SceneManager.LoadScene("Scene_Cliffside");
    }
    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        PauseMenuMenu.SetActive(false);
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        CurrentGameState = GameState.Paused;
        PauseMenuMenu.SetActive(true);
    }

    public void Settings()
    {
        Debug.Log("Settings button pressed");
    }

    public void LoadMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("Scene_MainMenu");
    }

    public void GameLostMenu()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        CurrentGameState = GameState.Lost;
        Cursor.lockState = CursorLockMode.None;
        //GameOverMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
