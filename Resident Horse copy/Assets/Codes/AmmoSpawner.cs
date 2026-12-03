
using UnityEngine;

public class AmmoSpawner : MonoBehaviour
{
    public GameObject ammoPrefab;
    public Transform[] spawnPoints;

    public float spawnInterval = 10f;
    public int maxAmmoBoxes = 4;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;

            int currentBoxes =
                FindObjectsByType<AmmoPickup>(
                    FindObjectsSortMode.None).Length;

            if (currentBoxes < maxAmmoBoxes)
            {
                SpawnAmmo();
            }
        }
    }

    void SpawnAmmo()
    {
        if (ammoPrefab == null ||
            spawnPoints.Length == 0)
            return;

        Transform point = spawnPoints[
            Random.Range(0, spawnPoints.Length)];

        if (point == null) return;

        Instantiate(
            ammoPrefab,
            point.position,
            point.rotation);
    }
}
