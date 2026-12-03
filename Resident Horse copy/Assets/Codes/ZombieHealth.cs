using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    public int health = 3;

    private bool isDead;
    private ZombieSound zombieSound;

    void Awake()
    {
        zombieSound = GetComponent<ZombieSound>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
        else
        {
            if (zombieSound != null)
                zombieSound.PlayHurt();
        }
    }

    void Die()
    {
        isDead = true;

        ZombieSpawner spawner =
            FindFirstObjectByType<ZombieSpawner>();

        if (spawner != null)
        {
            spawner.AddKill();
        }

        Destroy(gameObject);
    }
}