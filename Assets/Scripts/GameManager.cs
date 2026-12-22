using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool gameBegins = false;
    public AudioSource musicPlayer;
    public Canvas canvas;
    public RandomSpawner spawner;
    public PlayerShooting shooting;
    public RandomAmmoSpawner ammoSpawner;
    public Timer timer;
    public CanvasManager canvasManager;

    void Start()
    {
        musicPlayer.enabled = false;
        canvas.enabled = false;
        spawner.enabled = false;
        ammoSpawner.enabled = false;
        shooting.canFire = false;
        timer.enabled = false;
        canvasManager.enabled = false;
        StartCoroutine(StartGame());
    }

    private IEnumerator StartGame()
    {
        yield return new WaitForSeconds(7);

        gameBegins = true;
        musicPlayer.enabled = true;
        canvas.enabled = true;
        spawner.enabled = true;
        ammoSpawner.enabled = true;
        shooting.canFire = true;
        timer.enabled = true;
        canvasManager.enabled = true;
    }
}
