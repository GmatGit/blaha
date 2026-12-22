using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BusEnding : MonoBehaviour
{
    public GameObject player;
    private PlayerHp playerHp;

    private void Start()
    {
        playerHp = player.GetComponent<PlayerHp>();
    }

    void Update()
    {
        if (player != null)
        {
            float distance = Vector3.Distance(player.transform.position, transform.position);
            Debug.Log(distance);
            if (distance < 6 && playerHp.currentHp > 0)
            {
                Debug.Log("VÉGE");
                Application.Quit();
            }
        }
    }
}
