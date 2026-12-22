using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RandomSpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform player;
    public float spawnInterval = 3f;
    public float minX = -10f;
    public float maxX = 11f;
    public float spawnY = 1f;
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
            if (enemyPrefabs.Length == 0) continue;
            Vector3 randomSpawnPosition = new Vector3(Random.Range(minX, maxX), spawnY, Random.Range(minZ, maxZ));
            int random = Random.Range(0, enemyPrefabs.Length);
            GameObject spawnedEnemy = Instantiate(enemyPrefabs[random], randomSpawnPosition, Quaternion.identity);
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