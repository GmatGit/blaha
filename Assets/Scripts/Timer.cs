using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timer;
    public BusSpawner busSpawner;
    public float time = 61;
    public bool busSpawned = false;

    void Start()
    {
        timer = GetComponent<TextMeshProUGUI>();

        timer.SetText("Következő busz: " + TimeSpan.FromSeconds(time).ToString(@"m\:ss"));
    }

    void Update()
    {
        if (time > 0)
        {
            time -= Time.deltaTime;
            timer.SetText("Következő busz: " + TimeSpan.FromSeconds(time).ToString(@"m\:ss"));
        }
        else if (!busSpawned)
        {
            timer.SetText("FUSS A BUSZHOZ!");
            busSpawned = true;
            busSpawner.spawnBus = true;
        }
    }
}
