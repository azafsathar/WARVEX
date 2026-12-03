
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{

    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake()
    {
        GameOverMenu(false);
    }


    private void GameOverMenu(bool condition)
    {
        gameOverPanel.gameObject.SetActive(condition);
        retryButton.gameObject.SetActive(condition);
        settingsButton.gameObject.SetActive(condition);
        mainMenuButton.gameObject.SetActive(condition);
    }
    public void RetryButton()
    {
        GameManager.Instance.RetryGame();
    }

    public void MainMenuButton()
    {
        GameManager.Instance.ReturnToMainMenu();
    }

}
