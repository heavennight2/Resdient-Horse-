
using UnityEngine;
using UnityEngine.InputSystem;

public class LockedDoor : MonoBehaviour
{
    public float interactionDistance = 3f;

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

        if (distance <= interactionDistance &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (player.keys > 0)
            {
                player.keys--;
                Debug.Log("Door unlocked!");
                gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("It's locked. I need a key.");
            }
        }
    }
}
