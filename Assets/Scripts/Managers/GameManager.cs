
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton
    public static GameManager Instance { get; private set; }

    // Current game state
    public GameState CurrentGameState { get; private set; }

    private void Awake()
    {
        // Prevent duplicate GameManager instances
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Register this instance
        Instance = this;

        // Keep GameManager between scenes
        DontDestroyOnLoad(gameObject);

        // Initialize state based on active scene
        CurrentGameState = GetStateFromScene(
            SceneManager.GetActiveScene().name
        );
    }

    private void OnEnable()
    {
        PlayerHealth.OnPlayerDied += HandlePlayerDied;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        PlayerHealth.OnPlayerDied -= HandlePlayerDied;
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    // Change game state
    private void ChangeGameState(GameState newState)
    {
        if (CurrentGameState == newState)
            return;

        CurrentGameState = newState;

        Debug.Log("Game State Changed: " + CurrentGameState);
    }

    // Get state from scene name
    private GameState GetStateFromScene(string sceneName)
    {
        switch (sceneName)
        {
            case "MainMenuScene":
                return GameState.MainMenu;

            case "LoadingScene":
                return GameState.Loading;

            case "GameplayScene01":
                return GameState.Playing;

            case "AboutScene":
                return GameState.About;

            default:
                Debug.LogWarning(
                    "No GameState mapping found for scene: " + sceneName
                );

                return GameState.MainMenu;
        }
    }

    // Handle scene loading
    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;

        GameState sceneState = GetStateFromScene(scene.name);

        ChangeGameState(sceneState);
    }

    // Handle player death
    private void HandlePlayerDied()
    {
        if (CurrentGameState != GameState.Playing)
            return;

        Time.timeScale = 0f;

        ChangeGameState(GameState.GameOver);
    }

    // Start game
    public void StartGame()
    {
        if (CurrentGameState != GameState.MainMenu)
            return;

        LoadLoadingScene();
    }

    // Start a new game
    public void ConfirmNewGame()
    {
        if (CurrentGameState != GameState.MainMenu)
            return;

        LoadLoadingScene();
    }

    // Pause game
    public void PauseGame()
    {
        if (CurrentGameState != GameState.Playing)
            return;

        Time.timeScale = 0f;

        ChangeGameState(GameState.Paused);
    }

    // Resume game
    public void ResumeGame()
    {
        if (CurrentGameState != GameState.Paused)
            return;

        Time.timeScale = 1f;

        ChangeGameState(GameState.Playing);
    }

    // Retry game
    public void RetryGame()
    {
        if (CurrentGameState != GameState.GameOver)
            return;

        LoadLoadingScene();
    }

    // Continue from loading scene
    public void ContinueFromLoadingScene()
    {
        if (CurrentGameState != GameState.Loading)
            return;

        if (SceneController.Instance == null)
        {
            Debug.LogError("SceneController instance not found!");
            return;
        }

        SceneController.Instance.GameplayScene();
    }

    // Return to main menu
    public void ReturnToMainMenu()
    {
        if (CurrentGameState != GameState.Paused &&
            CurrentGameState != GameState.GameOver &&
            CurrentGameState != GameState.About)
            return;

        Time.timeScale = 1f;

        if (SceneController.Instance == null)
        {
            Debug.LogError("SceneController instance not found!");
            return;
        }

        SceneController.Instance.MainMenuScene();
    }

    // Open About scene
    public void AboutGame()
    {
        if (CurrentGameState != GameState.MainMenu)
            return;

        if (SceneController.Instance == null)
        {
            Debug.LogError("SceneController instance not found!");
            return;
        }

        SceneController.Instance.OpenAbout();
    }

    // Load loading scene
    private void LoadLoadingScene()
    {
        Time.timeScale = 1f;

        ChangeGameState(GameState.Loading);

        if (SceneController.Instance == null)
        {
            Debug.LogError("SceneController instance not found!");
            return;
        }

        SceneController.Instance.LoadingScene();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
