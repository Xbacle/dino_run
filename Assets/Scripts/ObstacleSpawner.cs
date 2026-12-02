using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Bản mẫu & Thời gian sinh")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float minSpawnTime = 1.2f;
    [SerializeField] private float maxSpawnTime = 2.5f;

    private float timer;
    private float nextSpawnTime;

    private void Start()
    {
        // Chọn thời gian chờ ngẫu nhiên cho cây xương rồng đầu tiên
        ResetTimer();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextSpawnTime)
        {
            SpawnObstacle();
            ResetTimer();
        }
    }

    private void SpawnObstacle()
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) return;

        // Chọn ngẫu nhiên 1 loại vật cản (Xương rồng hoặc Chim) và giữ độ cao Y của Prefab đó
        GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        Vector3 spawnPos = new Vector3(transform.position.x, prefab.transform.position.y, 0f);
        Instantiate(prefab, spawnPos, Quaternion.identity);
    }

    private void ResetTimer()
    {
        timer = 0f;
        nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }
}
