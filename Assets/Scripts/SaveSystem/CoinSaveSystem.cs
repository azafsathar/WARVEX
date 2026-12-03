using System;
using System.IO;
using UnityEngine;

public class CoinSaveSystem : MonoBehaviour
{
    public static CoinSaveSystem Instance { get; private set; }

    //private const string HIGH_SCORE_KEY = "HighScore";

    public static event Action<float> onHighScore;
    private PlayerData playerData;
    private string savePath;

    public float HighScore => playerData != null ? playerData.highScore : 0f;


    private void Awake()
    {
        // Prevent duplicate save systems.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep this object alive between scene transitions.
        DontDestroyOnLoad(gameObject);

        // Build the save-file path.
        savePath = Path.Combine(Application.persistentDataPath, "PlayerData.json");

        //Debug.Log("save file location:" + savePath);

        // Load saved data when the system initializes.
        LoadGame();
    }


    public void SaveGame()
    {

        if (ScoreManager.CurrentScore > playerData.highScore)
        {
            playerData.highScore = ScoreManager.CurrentScore;

            string json = JsonUtility.ToJson(playerData, true);

            File.WriteAllText(savePath, json);

            onHighScore?.Invoke(playerData.highScore);

        }

    }

    private void LoadGame()
    {
        //highScore = PlayerPrefs.GetFloat(HIGH_SCORE_KEY, 0);
        //onHighScore.Invoke(highScore);

        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);

            playerData = JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            playerData = new PlayerData();
        }

        
        onHighScore?.Invoke(playerData.highScore);
    }

    public void ResetSavedData()
    {

        playerData = new PlayerData();

        string json = JsonUtility.ToJson(playerData, true);

        File.WriteAllText(savePath, json);

        onHighScore?.Invoke(playerData.highScore);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }



}
