using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject turretPrefab;
    public float spawnRate = 1.5f;
    public float spawnY = 3.5f; // спавним в видимой области экрана

    private float nextSpawnTime;
    private bool isRunning = false;

    public void ActivateSpawner() => isRunning = true;

    void Update()
    {
        if (!isRunning || Time.timeScale == 0) return;
        if (Time.time > nextSpawnTime)
        {
            SpawnSomething();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnSomething()
    {
        float randomX = Random.Range(-6f, 6f);
        Vector3 pos = new Vector3(randomX, spawnY, 0f);

        // 30% шанс турели. Если нет её - спавним врага.
        GameObject toSpawn = (turretPrefab != null && Random.value < 0.3f) ? turretPrefab : enemyPrefab;

        Instantiate(toSpawn, pos, Quaternion.identity);
    }
}
