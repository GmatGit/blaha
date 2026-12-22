using UnityEngine;

public class BusSpawner : MonoBehaviour
{
    public GameObject bus;
    public GameObject player;
    public bool spawnBus = false;

    void Update()
    {
        if (spawnBus)
        {
            spawnBus = false;
            GameObject spawnedBus = Instantiate(bus, transform.position, transform.rotation);
            
            BusEnding ending = spawnedBus.GetComponent<BusEnding>();
            if (ending != null)
            {
                ending.player = player;
            }
        }
    }
}
