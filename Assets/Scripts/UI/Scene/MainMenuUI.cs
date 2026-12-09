
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    // Reference to the new game confirmation panel
    [SerializeField] private GameObject newGameConfirmationPanel;

    private void Awake()
    {
        // Hide the confirmation panel when the scene starts
        newGameConfirmationPanel.SetActive(false);
    }

    // Start the game
    public void PlayButton()
    {
        GameManager.Instance.StartGame();
    }

    // Show the new game confirmation panel
    public void NewGameButton()
    {
        newGameConfirmationPanel.SetActive(true);
    }

    // Confirm and start a new game
    public void ConfirmNewGameButton()
    {
        GameManager.Instance.ConfirmNewGame();
    }

    // Cancel and hide the confirmation panel
    public void CancelNewGameButton()
    {
        newGameConfirmationPanel.SetActive(false);
    }

    public void SettingsButtton()
    {
        GameManager.Instance.SettingsMenu();
    }

    // Exit the game
    public void ExitButton()
    {
        SceneController.Instance.ExitGame();
    }

    // Open the About scene
    public void AboutButton()
    {
        GameManager.Instance.AboutGame();
    }
}