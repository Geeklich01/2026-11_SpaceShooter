using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class HighScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leaderboardText;
    [SerializeField] private bool saveCurrentRunOnEnable = false;

    private void OnEnable()
    {
        if (saveCurrentRunOnEnable && ScoreManager.Instance != null)
        {
            ScoreManager.Instance.SaveNewScoreToLeaderboard();
        }

        RefreshLeaderboardDisplay();
    }

    private void RefreshLeaderboardDisplay()
    {
        if (leaderboardText == null) return;

        List<int> topScores = ScoreManager.Instance != null
            ? ScoreManager.Instance.GetTopScores()
            : GetSavedScoresFallback();

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("HIGH-SCORES");
        for (int i = 0; i < topScores.Count; i++)
        {
            sb.AppendLine($"{i + 1}. {topScores[i]:D6}");
        }

        leaderboardText.text = sb.ToString();
    }

    private List<int> GetSavedScoresFallback()
    {
        List<int> scores = new List<int>();
        for(int i = 0; i < 5; i++)
        {
            scores.Add(PlayerPrefs.GetInt($"HighScore_{i}"));
        }

        return scores;
    }
}
