
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class KillCounter : MonoBehaviour
{
    public static KillCounter Instance;

    public TMP_Text playerKillText;
    public TMP_Text enemyKillText;

    public int playerKills = 0;
    public int enemyKills = 0;

    [Header("Win/Lose Settings")]
    public int killsToWin = 1;
    public int deathsToLose = 1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateKillText();
    }

    public void AddPlayerKill()
    {
        playerKills++;

        Debug.Log("PLAYER KILLS: " + playerKills);

        UpdateKillText();
        CheckWinner();
    }

    public void AddEnemyKill()
    {
        enemyKills++;
        UpdateKillText();
        CheckWinner();
    }

    void UpdateKillText()
    {
        if (playerKillText != null)
            playerKillText.text = "Player Kills: " +
                playerKills + " / " + killsToWin;

        if (enemyKillText != null)
            enemyKillText.text = "Enemy Kills: " +
                enemyKills + " / " + deathsToLose;
    }

    void CheckWinner()
    {
        if (playerKills >= killsToWin)
        {
            Time.timeScale = 1f;

            if (SceneManager.GetActiveScene().name == "Level01")
            {
                SceneManager.LoadScene("Level02");
            }
            else if (SceneManager.GetActiveScene().name == "Level02")
            {
                SceneManager.LoadScene("WinScene");
            }
        }
        else if (enemyKills >= deathsToLose)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("LoseScene");
        }
    }
}
