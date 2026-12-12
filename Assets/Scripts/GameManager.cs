
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public string PlayerName;

    public int HighScore;
    public string HighScorePlayerName;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load the saved high score and player name.
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        HighScorePlayerName = PlayerPrefs.GetString("HighScorePlayerName", "Nobody");

        Debug.Log("GameManager initialized successfully!");
    }

    public void SaveHighScore(int score, string playerName)
    {
        HighScore = score;
        HighScorePlayerName = playerName;

        PlayerPrefs.SetInt("HighScore", HighScore);
        PlayerPrefs.SetString("HighScorePlayerName", HighScorePlayerName);
        PlayerPrefs.Save();
    }
}
