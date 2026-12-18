
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public Image healthBar;
    public float healthAmount = 100f;

    private bool isGameOver = false;

    private void Start()
    {
        Time.timeScale = 1f;

        healthAmount = 100f;

        if (healthBar != null)
        {
            healthBar.fillAmount = 1f;
        }
    }

    public void TakeDamage(float damage)
    {
        if (isGameOver) return;

        healthAmount -= damage;
        healthAmount = Mathf.Clamp(healthAmount, 0, 100);

        if (healthBar != null)
        {
            healthBar.fillAmount = healthAmount / 100f;
        }

        Debug.Log("Player Health: " + healthAmount);

        if (healthAmount <= 0)
        {
            PlayerDied();
        }
    }

    private void PlayerDied()
    {
        Debug.Log("Player was defeated!");

        if (KillCounter.Instance != null)
        {
            KillCounter.Instance.AddEnemyKill();
        }

        // Restore health for the next round
        healthAmount = 100f;

        if (healthBar != null)
        {
            healthBar.fillAmount = 1f;
        }
    }

    public void Heal(float healingAmount)
    {
        if (isGameOver) return;

        healthAmount += healingAmount;
        healthAmount = Mathf.Clamp(healthAmount, 0, 100);

        if (healthBar != null)
        {
            healthBar.fillAmount = healthAmount / 100f;
        }
    }
}
