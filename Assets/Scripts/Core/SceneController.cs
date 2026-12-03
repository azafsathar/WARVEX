
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // Singleton instance
    public static SceneController Instance { get; private set; }

    private void Awake()
    {
        // Prevent duplicate SceneController instances
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Register this instance
        Instance = this;

        // Preserve this object between scene transitions
        DontDestroyOnLoad(gameObject);
    }

    public void MainMenuScene()
    {
        LoadScene("MainMenuScene");
    }

    public void GameplayScene()
    {
        LoadScene("GameplayScene01");
    }

    public void LoadingScene()
    {
        LoadScene("LoadingScene");
    }

    public void OpenAbout()
    {
        LoadScene("AboutScene");
    }

    private void LoadScene(string sceneName)
    {
        // Reset pause state before changing scenes
        Time.timeScale = 1f;

        // Load the requested scene
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }

    public void ExitGame()
    {
        Application.Quit();

    }

    private void OnDestroy()
    {
        // Clear the Singleton only if this is the registered instance
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
