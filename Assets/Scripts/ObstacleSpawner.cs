using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Bản mẫu & Thời gian sinh")]
    [SerializeField] private GameObject obstaclePrefab;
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
        // Sinh ra 1 bản sao của Prefab ngay tại vị trí của Spawner
        Instantiate(obstaclePrefab, transform.position, Quaternion.identity);
    }

    private void ResetTimer()
    {
        timer = 0f;
        nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }
}
