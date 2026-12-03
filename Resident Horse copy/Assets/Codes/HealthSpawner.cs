
using UnityEngine;

public class HealthSpawner : MonoBehaviour
{
    public GameObject healthPrefab;
    public Transform[] spawnPoints;

    public float spawnInterval = 15f;
    public int maxHealthBoxes = 3;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;

            int currentBoxes =
                FindObjectsByType<HealthPickup>(
                    FindObjectsSortMode.None).Length;

            if (currentBoxes < maxHealthBoxes)
            {
                SpawnHealth();
            }
        }
    }

    void SpawnHealth()
    {
        if (healthPrefab == null ||
            spawnPoints == null ||
            spawnPoints.Length == 0)
            return;

        Transform point = spawnPoints[
            Random.Range(0, spawnPoints.Length)];

        if (point == null) return;

        Instantiate(
            healthPrefab,
            point.position,
            point.rotation);
    }
}
