
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public ZombieSpawner zombieSpawner;

    public GameObject gameOverPanel;
    public TMP_Text finalRoundText;
    public TMP_Text finalKillsText;

    private bool gameEnded;

    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (gameEnded || playerHealth == null)
            return;

        if (playerHealth.currentHealth <= 0)
        {
            ShowGameOver();
        }
    }

    void ShowGameOver()
    {
        gameEnded = true;

        gameOverPanel.SetActive(true);

        finalRoundText.text =
            "ROUND REACHED: " + zombieSpawner.currentRound;

        finalKillsText.text =
            "TOTAL KILLS: " + zombieSpawner.totalKills;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}
