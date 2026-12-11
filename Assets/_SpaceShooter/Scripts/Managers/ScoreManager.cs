using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance {  get; private set; }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Combo Settings")]
    [SerializeField] private float comboReset = 2.5f;

    private int cuerrentScore = 0;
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
        cuerrentScore += pointsEarned;
        UpdateUI();
    }

    private void UpdateUI()
    {
        scoreText.text = $"{cuerrentScore:D6}";
    }
}
