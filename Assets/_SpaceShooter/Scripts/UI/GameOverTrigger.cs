using UnityEngine;

public class GameOverTrigger : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject gameOverPanel;

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDied += HandlePlayerDied;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDied -= HandlePlayerDied;
        }
    }

    private void HandlePlayerDied()
    {
        if (gameOverPanel != null)
        {
            Time.timeScale = 0.0f;
            gameOverPanel.SetActive(true);
        }
    }
}
