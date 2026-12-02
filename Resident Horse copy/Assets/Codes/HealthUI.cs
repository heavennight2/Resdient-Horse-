
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthUI : MonoBehaviour
{
    public PlayerHealth playerHealth;

    public Slider healthBar;
    public Image fillImage;
    public TMP_Text healthText;

    void Update()
    {
        if (playerHealth == null) return;

        healthBar.maxValue = playerHealth.maxHealth;
        healthBar.value = playerHealth.currentHealth;

        healthText.text = "HEALTH " +
            playerHealth.currentHealth + "/" +
            playerHealth.maxHealth;

        float percent = (float)playerHealth.currentHealth /
            playerHealth.maxHealth;

        if (percent > 0.5f)
        {
            fillImage.color = Color.green;
        }
        else if (percent > 0.25f)
        {
            fillImage.color = Color.yellow;
        }
        else
        {
            fillImage.color = Color.red;
        }
    }
}
