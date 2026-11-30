
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyPickup : MonoBehaviour
{
    public float pickupDistance = 2.5f;

    private HorseInventory player;

    void Start()
    {
        player = FindFirstObjectByType<HorseInventory>();
    }

    void Update()
    {
        if (player == null || Keyboard.current == null)
            return;

        float distance = Vector3.Distance(
            transform.position, player.transform.position);

        if (distance <= pickupDistance &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            player.keys++;
            Debug.Log("You picked up a key!");
            Destroy(gameObject);
        }
    }
}
