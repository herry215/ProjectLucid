using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int enemyCount = 3;
    public float spawnRadius = 5f;

    void Start()
    {
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            Vector2 spawnPos = GetRandomSpawnPos();
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }

    Vector2 GetRandomSpawnPos()
    {
        Vector2 pos;
        do
        {
            pos = new Vector2(
                Random.Range(-8f, 8f),
                Random.Range(-8f, 8f)
            );
        }
        while (Vector2.Distance(pos, Vector2.zero) < 3f);
        // 플레이어 시작 위치 근처엔 스폰 안 함

        return pos;
    }
}
