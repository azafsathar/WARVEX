using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    // Reference to the UI text that displays the player's score
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    // Reference to the UI image that displays the player's health bar
    [SerializeField] private Image healthBar;

    // Reference to the pause button
    [SerializeField] private Button pauseButton;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] public GameObject MainMenuExitConfirmationUI;


    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += UpdateHealth;
        ScoreManager.OnScoreChanged += UpdateScore;
        CoinSaveSystem.onHighScore += UpdateHighScore;

    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= UpdateHealth;
        ScoreManager.OnScoreChanged -= UpdateScore;
        CoinSaveSystem.onHighScore -= UpdateHighScore;

    }

    private void Awake()
    {
        pauseButton.gameObject.SetActive(true);

        pausePanel.SetActive(false);

        MainMenuExitConfirmationUI.gameObject.SetActive(false);
    }

    private void Start()
    {
        UpdateScore(ScoreManager.CurrentScore);

        if (CoinSaveSystem.Instance != null)
        {
            UpdateHighScore(CoinSaveSystem.Instance.HighScore);
        }
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Keyboard.current == null)
                return;

            if (GameManager.Instance.CurrentGameState == GameState.Playing)
            {
                PauseGameButton();
            }
            else if (GameManager.Instance.CurrentGameState == GameState.Paused)
            {
                ResumeGameButton();
            }
        }
    }

    // Update the health bar whenever the player's health changes
    private void UpdateHealth(float currentHealth)
    {
        // Convert the current health value into a fill amount between 0 and 1
        healthBar.fillAmount = currentHealth / 100f;
    }

    // Update the score text whenever the player's score changes
    private void UpdateScore(float score)
    {
        // Display the updated score on the UI
        scoreText.text = "Score: " + score;
    }

    private void UpdateHighScore(float score)
    {
        highScoreText.text = "High Score: " + score;
    }


    public void PauseGameButton()
    {
        //AudioManager.Instance.PlayMenuBG();

        pausePanel.SetActive(true);

        GameManager.Instance.PauseGame();
    }

    public void ResumeGameButton()
    {
        //AudioManager.Instance.PlayMainBG();

        pausePanel.SetActive(false);

        GameManager.Instance.ResumeGame();
    }

    public void SaveGameButton()
    {
        CoinSaveSystem.Instance.SaveGame();
    }

    public void MissionButton()
    {

    }

    public void MainMenu()
    {
        pausePanel.gameObject.SetActive(false);
        MainMenuExitConfirmationUI.gameObject.SetActive(true);

    }

    public void ConfirmtoMainMenu()
    {
        GameManager.Instance.ReturnToMainMenu();
    }
    public void CanceltoMainMenu()
    {
        MainMenuExitConfirmationUI.gameObject.SetActive(false);
        pausePanel.gameObject.SetActive(true);
    }
}