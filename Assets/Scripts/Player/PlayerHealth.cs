using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public string gameOverSceneName = "GameOverScene";

    private HealthUI healthUI;

    void Start()
    {
        currentHealth = maxHealth;

        // Find HealthUI script in the scene
        healthUI = FindObjectOfType<HealthUI>();
        if (healthUI != null)
        {
            healthUI.UpdateHearts(currentHealth);
        }
    }

    public void TakeDamage()
    {
        currentHealth--;

        Debug.Log("Player hit! Remaining HP: " + currentHealth);

        if (healthUI != null)
        {
            healthUI.UpdateHearts(currentHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player is dead. Loading scene...");
        SceneManager.LoadScene(gameOverSceneName);
    }
}