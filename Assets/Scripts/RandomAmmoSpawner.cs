using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class RandomAmmoSpawner : MonoBehaviour
{
    public GameObject ammo;
    public GameObject player;
    public float spawnInterval = 3f;
    public float minX = -10f;
    public float maxX = 11f;
    public float spawnY = 20f;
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
            if (ammo == null || player == null) Destroy(gameObject);
            Vector3 randomSpawnPosition = new Vector3(Random.Range(minX, maxX), spawnY, Random.Range(minZ, maxZ));
            GameObject spawnedAmmo = Instantiate(ammo, randomSpawnPosition, Quaternion.identity);
            AmmoPickup pickup = spawnedAmmo.GetComponent<AmmoPickup>();
            if (pickup != null)
            {
                pickup.player = player;
            }
        }
    }
}
