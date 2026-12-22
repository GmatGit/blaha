using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public GameObject player;
    private PlayerShooting shooting;
    void Start()
    {
        shooting = player.GetComponent<PlayerShooting>();
    }

    void Update()
    {
        transform.LookAt(player.transform);

        float distance = Vector3.Distance(player.transform.position, transform.position);
        if (player != null && distance < 1)
        {
            shooting.magazineSize = shooting.maxMagSize;
            Destroy(gameObject);
        }
    }
}
