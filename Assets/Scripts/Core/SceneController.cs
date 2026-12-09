using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // Provides a single global instance of the SceneController.
    public static SceneController Instance { get; private set; }

    private void Awake()
    {
        // Set this object as the main instance.
        Instance = this;

        // Keep this object alive when changing scenes.
        DontDestroyOnLoad(gameObject);
    }
    private void OnEnable()
    {
        GameManager.Instance.OnGameStateChanged += GetCurrentGameState;
    }
    private void OnDisable()
    {
        GameManager.Instance.OnGameStateChanged -= GetCurrentGameState;
    }
    public void GetCurrentGameState(GameState gameState)
    {
        if (gameState == GameState.GameOver)
        {
            GameOverScene();
        }
        
    }
    // Loads the main menu scene.
    public void MainMenuScene()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    // Loads the gameplay scene.
    public void GameplayScene()
    {
        SceneManager.LoadScene("GameplayScene01");
    }

    // Loads the loading scene.
    public void LoadingScene()
    {
        SceneManager.LoadScene("LoadingScene");
    }

    public void GameOverScene()
    {
        SceneManager.LoadScene("GameOverScene");
    }
    // Opens the about scene.
    public void OpenAbout()
    {
        SceneManager.LoadScene("AboutScene");
    }

    // Closes the game application.
    public void ExitGame()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        // Clear the instance when this object is destroyed.
        if (Instance == this)
        {
            Instance = null;
        }
    }
}