
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 3;
    public AudioClip pickupSound;

    private bool collected;

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null) return;

        if (player.currentHealth >= player.maxHealth)
            return;

        if (player.currentHealth <= 0)
            return;

        collected = true;

        player.Heal(healAmount);

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound, transform.position);
        }

        Destroy(gameObject);
    }
}
