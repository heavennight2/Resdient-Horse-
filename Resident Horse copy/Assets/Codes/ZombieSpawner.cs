
using UnityEngine;
using TMPro;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Zombie Types")]
    public GameObject zombieType1;
    public GameObject zombieType2;

    [Header("Spawn Settings")]
    public Transform[] spawnPoints;
    public int maxZombies = 8;
    public float roundBreak = 5f;

    [Header("Round Settings")]
    public int currentRound = 1;

    [Header("UI")]
    public TMP_Text roundText;
    public TMP_Text killText;

    private int zombiesToSpawn;
    private int spawnedZombies;

    public int totalKills;

    private float timer;
    private float spawnInterval;
    private bool waitingForRound;

    void Start()
    {
        StartRound();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        timer -= Time.deltaTime;

        if (waitingForRound)
        {
            if (timer <= 0f)
            {
                currentRound++;
                StartRound();
            }

            return;
        }

        int aliveZombies =
            FindObjectsByType<ZombieHealth>(
                FindObjectsSortMode.None).Length;

        if (spawnedZombies < zombiesToSpawn)
        {
            if (timer <= 0f &&
                aliveZombies < maxZombies)
            {
                SpawnZombie();
            }
        }
        else if (aliveZombies == 0)
        {
            waitingForRound = true;
            timer = roundBreak;

            if (roundText != null)
                roundText.text = "ROUND COMPLETE";
        }
    }

    void StartRound()
    {
        waitingForRound = false;
        spawnedZombies = 0;

        zombiesToSpawn = currentRound * 5;

        spawnInterval = Mathf.Max(
            1f, 5f - currentRound);

        timer = 0f;

        if (roundText != null)
            roundText.text = "ROUND " + currentRound;

        UpdateKillUI();
    }

    void SpawnZombie()
    {
        if (spawnPoints == null ||
            spawnPoints.Length == 0)
            return;

        Transform point = spawnPoints[
            Random.Range(0, spawnPoints.Length)];

        float type2Chance = Mathf.Min(
            0.15f + currentRound * 0.1f,
            0.65f);

        GameObject selectedZombie =
            Random.value < type2Chance
            ? zombieType2
            : zombieType1;

        if (selectedZombie == null || point == null)
            return;

        Instantiate(
            selectedZombie,
            point.position,
            point.rotation);

        spawnedZombies++;
        timer = spawnInterval;
    }

    public void AddKill()
    {
        totalKills++;
        UpdateKillUI();
    }

    void UpdateKillUI()
    {
        if (killText != null)
            killText.text = "KILLS: " + totalKills;
    }
}
