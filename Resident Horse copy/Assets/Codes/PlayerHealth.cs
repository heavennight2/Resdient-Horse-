
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 10;
    public int currentHealth;

    private bool isDead;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage);

        if (currentHealth <= 0)
        {
            isDead = true;
            Debug.Log("Game Over");
            Time.timeScale = 0f;
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth);
    }
}
