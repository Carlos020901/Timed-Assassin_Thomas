
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public TMP_Text timerText;

    [Header("Timer Settings")]
    public float timeRemaining = 60f;

    private bool timerRunning = true;

    void Start()
    {
        Time.timeScale = 1f;
        UpdateTimerDisplay();
    }

    void Update()
    {
        if (!timerRunning)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            timerRunning = false;

            UpdateTimerDisplay();

            Time.timeScale = 1f;
            SceneManager.LoadScene("LoseScene");

            return;
        }

        UpdateTimerDisplay();
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timerText.text = string.Format(
            "Time: {0:00}:{1:00}",
            minutes,
            seconds
        );
    }
}
