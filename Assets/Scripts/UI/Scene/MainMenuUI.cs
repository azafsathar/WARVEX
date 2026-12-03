
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    // References to the main menu buttons
    [SerializeField] private Button playButton;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button aboutButton;
    [SerializeField] private GameObject newGameConfirmationPanel;

    private void Awake()
    {

        MainMenu(true);
        newGameConfirmationPanel.SetActive(false);
    }

    public void PlayButton()
    {


        GameManager.Instance.StartGame();
    }
    public void NewGameButton()
    {
        // Hide the main menu buttons.
        MainMenu(false);

        // Show the confirmation panel.
        newGameConfirmationPanel.SetActive(true);

    }

    public void ConfirmNewGameButton()
    {
        // Reset and start only after the player confirms.
        GameManager.Instance.ConfirmNewGame();
    }
    public void CancelNewGameButton()
    {
        newGameConfirmationPanel.SetActive(false);

        // Return to the normal Main Menu.
        MainMenu(true);
    }


    // Called when the Exit button is clicked
    public void ExitButton()
    {
        // Close the game application
        SceneController.Instance.ExitGame();
    }

    // Called when the About button is clicked
    public void AboutButton()
    {
        // Open the about scene
        GameManager.Instance.AboutGame();
    }

    // Show or hide all main menu buttons
    private void MainMenu(bool condition)
    {
        playButton.gameObject.SetActive(condition);
        newGameButton.gameObject.SetActive(condition);
        settingsButton.gameObject.SetActive(condition);
        exitButton.gameObject.SetActive(condition);
        aboutButton.gameObject.SetActive(condition);
    }
}