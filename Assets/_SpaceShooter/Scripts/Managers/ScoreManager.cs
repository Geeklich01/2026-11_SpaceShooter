using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance {  get; private set; }
    private const string HighScoreKeyPrefix = "HighScore_";
    private const int MaxHighScores = 5;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Combo Settings")]
    [SerializeField] private float comboReset = 2.5f;

    private int currentScore = 0;
    private int comboCount = 0;
    private float comboTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (comboCount > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0.0f)
            {
                comboCount = 0;
                UpdateUI();
            }
        }    
    }

    public void AddKillScore(int basePoints)
    {
        comboCount++;
        comboTimer = comboReset;
        int pointsEarned = basePoints * comboCount;
        currentScore += pointsEarned;
        UpdateUI();
    }

    private void UpdateUI()
    {
        scoreText.text = $"{currentScore:D6}";
    }

    public List<int> GetTopScores()
    {
        List<int> scores = new List<int>();
        for(int i = 0; i < MaxHighScores; i++)
        {
            scores.Add(PlayerPrefs.GetInt(HighScoreKeyPrefix + i, 0));
        }

        return scores;
    }

    public void SaveNewScoreToLeaderboard()
    {
        if (currentScore <= 0) return;

        List<int> scores = GetTopScores();
        scores.Add(currentScore);

        scores.Sort((a, b) => b.CompareTo(a));
        if (scores.Count > MaxHighScores)
        {
            scores.RemoveRange(MaxHighScores, scores.Count - MaxHighScores);
        }

        for (int i = 0; i < MaxHighScores; i++)
        {
            PlayerPrefs.SetInt(HighScoreKeyPrefix + i, scores[i]);
        }

        PlayerPrefs.Save();
    }
}
