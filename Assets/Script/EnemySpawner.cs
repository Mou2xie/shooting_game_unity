using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;      // The enemy to spawn
    public Transform[] spawnPoints;     // Places enemies can appear
    
    [Header("Spawn Settings")]
    public float baseSpawnInterval = 5.0f; // Wave 1: 5s
    public float minSpawnInterval = 1.0f;  // Cap at 1s
    public float waveDifficultyFactor = 1.0f; // Reduce by 1s per wave

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnEnemy();

            // Calculate delay based on Wave
            // Wave 1 -> 5.0 - 0 = 5.0s
            // Wave 2 -> 5.0 - 1 = 4.0s
            // ...
            // Wave 5 -> 5.0 - 4 = 1.0s
            int currentWave = KillCounter.lastWave;
            float reduction = (currentWave - 1) * waveDifficultyFactor;
            float currentDelay = Mathf.Max(minSpawnInterval, baseSpawnInterval - reduction);

            yield return new WaitForSeconds(currentDelay);
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length == 0 || enemyPrefab == null)
            return;

        // Pick a random spawn point
        int index = Random.Range(0, spawnPoints.Length);
        Transform point = spawnPoints[index];

        // Spawn the enemy at that point
        Instantiate(enemyPrefab, point.position, point.rotation);
    }
}
