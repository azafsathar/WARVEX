
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Creates a single global GameManager instance.
    public static GameManager Instance { get; private set; }

    // Stores the current game state.
    public GameState CurrentGameState { get; private set; }

    // Notifies other scripts when the game state changes.
    public event Action<GameState> OnGameStateChanged;

    private void Awake()
    {
        // Prevents duplicate GameManager objects.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Sets this object as the main instance.
        Instance = this;

        // Keeps the GameManager alive between scenes.
        DontDestroyOnLoad(gameObject);

        // Sets the initial game state.
        UpdateGameState(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        // Listens for scene changes and player death.
        SceneManager.sceneLoaded += HandleSceneLoaded;
        PlayerAnimation.OnDeathAnimationCompleted += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        // Removes event subscriptions.
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        PlayerAnimation.OnDeathAnimationCompleted -= HandlePlayerDeath;
    }

    private void ChangeGameState(GameState newState)
    {
        // Stops if the state has not changed.
        if (CurrentGameState == newState)
            return;

        // Updates the current game state.
        CurrentGameState = newState;

        // Notifies other scripts about the change.
        OnGameStateChanged?.Invoke(newState);

        Debug.Log("Game State: " + newState);
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Resets game time after loading a scene.
        Time.timeScale = 1f;

        // Updates the game state based on the new scene.
        UpdateGameState(scene.name);
    }

    private void UpdateGameState(string sceneName)
    {
        // Sets the game state according to the active scene.
        switch (sceneName)
        {
            case "MainMenuScene":
                ChangeGameState(GameState.MainMenu);
                break;

            case "LoadingScene":
                ChangeGameState(GameState.Loading);
                break;

            case "GameplayScene01":
                ChangeGameState(GameState.Playing);
                break;

            case "SettingsScene":
                ChangeGameState(GameState.Settings);
                break;

            case "AboutScene":
                ChangeGameState(GameState.About);
                break;
        }
    }

    private void HandlePlayerDeath()
    {
        if (CurrentGameState != GameState.Playing)
            return;
        // Changes the game state when the death animation finishes.
        ChangeGameState(GameState.GameOver);
    }

    public void PauseGame()
    {
        // Pauses the game.
        Time.timeScale = 0f;
        ChangeGameState(GameState.Paused);
    }

    public void ResumeGame()
    {
        // Resumes the game.
        Time.timeScale = 1f;
        ChangeGameState(GameState.Playing);
    }


    public void StartGame()
    {
        // Allow starting a game only from the main menu.
        if (CurrentGameState != GameState.MainMenu)
            return;

        // Opens the loading scene to start the game.
        SceneController.Instance.LoadingScene();
    }

    public void ConfirmNewGame()
    {
        // Allow starting a new game only from the main menu.
        if (CurrentGameState != GameState.MainMenu)
            return;

        // Load the loading scene.
        SceneController.Instance.LoadingScene();
    }

    public void ContinueFromLoadingScene()
    {
        SceneManager.LoadScene("GameplayScene01");
    }
    public void RetryGame()
    {
        // Allow starting a game only from the  Game Over Menu.
        if (CurrentGameState != GameState.GameOver)
            return;

        // Resets game time and starts again.
        Time.timeScale = 1f;
        SceneController.Instance.LoadingScene();
    }

    public void ReturnToMainMenu()
    {
        // Resets game time and returns to the main menu.
        Time.timeScale = 1f;
        SceneController.Instance.MainMenuScene();
    }

    public void SettingsMenu()
    {
        // Opens the settings scene.
        SceneManager.LoadScene("SettingsScene");
    }

    public void AboutGame()
    {
        // Opens the about scene.
        SceneController.Instance.OpenAbout();
    }
}
