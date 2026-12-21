using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RandomSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    public float spawnInterval = 3f;
    public float minX = -10f;
    public float maxX = 11f;
    public float spawnY = 5f;
    public float minZ = -10f;
    public float maxZ = 11f;
    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }
    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (enemyPrefab == null) continue;
            Vector3 randomSpawnPosition = new Vector3(Random.Range(minX, maxX), spawnY, Random.Range(minZ, maxZ));
            GameObject spawnedEnemy = Instantiate(enemyPrefab, randomSpawnPosition, Quaternion.identity);
            EnemyFollow follow = spawnedEnemy.GetComponent<EnemyFollow>();
            if (follow != null)
            {
                if (player != null)
                {
                    follow.player = player;
                }
                if (follow.enemy == null)
                {
                    follow.enemy = spawnedEnemy.GetComponent<NavMeshAgent>();
                }
            }
        }
    }
}