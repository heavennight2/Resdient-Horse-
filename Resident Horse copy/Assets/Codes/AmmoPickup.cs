
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int ammoAmount = 12;
    public AudioClip pickupSound;

    private bool collected;

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        HorseShooting player =
            other.GetComponentInParent<HorseShooting>();

        if (player == null)
            return;

        if (player.reserveAmmo >= player.maxReserveAmmo)
            return;

        collected = true;

        player.AddAmmo(ammoAmount);

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound, transform.position);
        }

        Destroy(gameObject);
    }
}
