using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform stimulus;
    public Transform attackTarget;
    public int spawnCount = 20;
    public float spawnRadius = 15f;
    [Min(1)] public int spawnBatchSize = 100;

    void Start()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner precisa de um prefab de inimigo.", this);
            return;
        }

        StartCoroutine(SpawnEnemiesInBatches());
    }

    IEnumerator SpawnEnemiesInBatches()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPosition = transform.position + (Vector3)randomOffset;

            GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            EnemyUnit enemy = newEnemy.GetComponent<EnemyUnit>();
            if (enemy == null)
            {
                Debug.LogError("O prefab de inimigo precisa ter o componente EnemyUnit.", newEnemy);
                Destroy(newEnemy);
                continue;
            }

            enemy.ConfigureTargets(stimulus, attackTarget);

            if ((i + 1) % Mathf.Max(1, spawnBatchSize) == 0)
                yield return null;
        }
    }
}
