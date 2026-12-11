using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Image healthBar;
    [SerializeField] private PlayerHealth playerHealth;

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged += UpadateHealthBar;
    }

    private void OnDisable()
    {
        if(playerHealth != null)
            playerHealth.OnHealthChanged -= UpadateHealthBar;
    }

    private void UpadateHealthBar(int currentHealth, int maxHealth) 
        => healthBar.fillAmount = (float)currentHealth / maxHealth;
}
