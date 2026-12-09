
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    // References to the UI texts that display the player's score and high score
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    // Reference to the UI image that displays the player's health
    [SerializeField] private Image healthBar;

    // References to the pause button and pause panel
    [SerializeField] private Button pauseButton;
    [SerializeField] private GameObject pausePanel;

    // Reference to the confirmation panel for returning to the main menu
    [SerializeField] public GameObject MainMenuExitConfirmationUI;

    private void OnEnable()
    {
        // Subscribe to events to receive health, score, and high-score updates
        PlayerHealth.OnHealthChanged += UpdateHealth;
        ScoreManager.OnScoreChanged += UpdateScore;
        SaveSystem.onHighScore += UpdateHighScore;
    }

    private void OnDisable()
    {
        // Unsubscribe from events when this component is disabled
        PlayerHealth.OnHealthChanged -= UpdateHealth;
        ScoreManager.OnScoreChanged -= UpdateScore;
        SaveSystem.onHighScore -= UpdateHighScore;
    }

    private void Awake()
    {
        // Show the pause button and hide both confirmation panels
        pauseButton.gameObject.SetActive(true);
        pausePanel.SetActive(false);
        MainMenuExitConfirmationUI.gameObject.SetActive(false);
    }

    private void Update()
    {
        // Check whether the Escape key was pressed
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Pause the game when it is playing
            if (GameManager.Instance.CurrentGameState == GameState.Playing)
            {
                PauseGameButton();
            }
            // Resume the game when it is paused
            else if (GameManager.Instance.CurrentGameState == GameState.Paused)
            {
                ResumeGameButton();
            }
        }
    }

    // Update the health bar whenever the player's health changes
    private void UpdateHealth(float currentHealth)
    {
        // Convert health into a fill amount between 0 and 1
        healthBar.fillAmount = currentHealth / 100f;
    }

    // Update the score text whenever the player's score changes
    private void UpdateScore(float score)
    {
        // Display the updated score
        scoreText.text = "Score: " + score;
    }

    // Update the high-score text whenever the saved high score changes
    private void UpdateHighScore(float score)
    {
        highScoreText.text = "High Score: " + score;
    }

    // Pause the game and show the pause panel
    public void PauseGameButton()
    {
        //AudioManager.Instance.PlayMenuBG();

        pauseButton.gameObject.SetActive(false);
        pausePanel.SetActive(true);

        GameManager.Instance.PauseGame();
    }

    // Resume the game and hide the pause panel
    public void ResumeGameButton()
    {
        //AudioManager.Instance.PlayMainBG();

        pauseButton.gameObject.SetActive(true);
        pausePanel.SetActive(false);

        GameManager.Instance.ResumeGame();
    }

    // Save the current game data
    public void SaveGameButton()
    {
        SaveSystem.Instance.SaveGame();
    }

    // Called when the Mission button is clicked
    public void MissionButton()
    {

    }

    // Show the confirmation panel before returning to the main menu
    public void MainMenu()
    {
        pausePanel.gameObject.SetActive(false);
        MainMenuExitConfirmationUI.gameObject.SetActive(true);
    }

    // Confirm and return to the main menu
    public void ConfirmtoMainMenu()
    {
        GameManager.Instance.ReturnToMainMenu();
    }

    // Cancel the return action and show the pause panel again
    public void CanceltoMainMenu()
    {
        MainMenuExitConfirmationUI.gameObject.SetActive(false);
        pausePanel.gameObject.SetActive(true);
    }
}