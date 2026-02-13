using UnityEngine;

public class WaveSpawnManager : MonoBehaviour
{
    public Wave[] waves;
    public WaveController wavecontroller;

    private int currentWave;

    void Start()
    {
        currentWave = 0;
        wavecontroller.Changewave(waves[0]);
    }

    void Update()
    {
        if (wavecontroller.IsCompleted()) 
        {
            currentWave++;
            if (currentWave < waves.Length) 
            {
              wavecontroller.Changewave(waves[currentWave]);
            }
        }
    }
}