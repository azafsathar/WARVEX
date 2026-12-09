
using UnityEngine;

public class GameOverUI : MonoBehaviour
{

    public void RetryButton()
    {
        // Restart the game
        GameManager.Instance.RetryGame();
    }

    public void SettingsButton()
    {
        GameManager.Instance.SettingsMenu();
    }
    public void MainMenuButton()
    {
        // Return to the main menu
        GameManager.Instance.ReturnToMainMenu();
    }
}
