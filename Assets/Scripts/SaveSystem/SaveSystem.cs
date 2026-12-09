
using System;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    // Event to notify when the high score changes.
    public static event Action<float> onHighScore;

    private PlayerData playerData;
    private string savePath;

    private void Awake()
    {
        // Prevent duplicate SaveSystem objects.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep this object alive between scenes.
        DontDestroyOnLoad(gameObject);

        // Set the path for the save file.
        savePath = Path.Combine(Application.persistentDataPath, "PlayerData.json");

        // Load saved data when the game starts.
        LoadGame();
    }

    public void SaveGame()
    {
        // Check if the current score is higher than the saved high score.
        if (ScoreManager.CurrentScore > playerData.highScore)
        {
            // Update the high score.
            playerData.highScore = ScoreManager.CurrentScore;

            // Convert player data into JSON format.
            string json = JsonUtility.ToJson(playerData, true);

            // Write the JSON data to the save file.
            File.WriteAllText(savePath, json);

            // Notify other scripts about the new high score.
            onHighScore?.Invoke(playerData.highScore);
        }
    }

    private void LoadGame()
    {
        // Check if a save file already exists.
        if (File.Exists(savePath))
        {
            // Read the saved JSON data from the file.
            string json = File.ReadAllText(savePath);

            // Convert JSON data back into a PlayerData object.
            playerData = JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            // Create new player data if no save file exists.
            playerData = new PlayerData();
        }

        // Notify other scripts about the loaded high score.
        onHighScore?.Invoke(playerData.highScore);
    }

    public void ResetSavedData()
    {
        // Reset player data to its default values.
        playerData = new PlayerData();

        // Convert the reset data into JSON format.
        string json = JsonUtility.ToJson(playerData, true);

        // Save the reset data to the file.
        File.WriteAllText(savePath, json);

        // Notify other scripts that the high score has been reset.
        onHighScore?.Invoke(playerData.highScore);
    }

    private void OnDestroy()
    {
        // Clear the singleton reference when this object is destroyed.
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
