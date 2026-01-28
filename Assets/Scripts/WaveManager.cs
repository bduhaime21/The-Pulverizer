using UnityEngine;
using System.Collections;
using UnityEngine.SocialPlatforms.Impl;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    public UserInterfaceManager UIManager;
    public EnemyPool EnemyPool;

    [Header("Enemy Spawn")]
    public Transform[] SpawnPoints;

    [Header("General")]
    public int TargetsPerWave;
    public bool EndWave;

    [Header("Private")]
    private int TargetsNeeded;
    private int TargetsAlive = 0;

    [Header("Time")]
    public float TimeBeforeNextWave = 8f;
    public float StartCountdown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TargetsNeeded = TargetsPerWave;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCountdown();

        // If the countdown value is equal to 0 and waves are not finished
        if (StartCountdown == 0 && EndWave == false)
        {
            // Start the enum loop
            StartCoroutine(SpawnWave());
            EndWave = true;
        }
    }

    // Enum that will continue repeating
    IEnumerator SpawnWave()
    {
        // Update wave count text
        UIManager.UpdateWaveText();

        // Check if waves are finished
        if (EndWave == false)
        {
            // For loop to update the wave index value
            for (int i = 0; i < TargetsPerWave; i++)
            {
                // Spawn enemy function
                SpawnEnemy();
                // Wait 2 secs before spawning another enemy
                yield return new WaitForSeconds(0.6f);
            }
        }
    }

    // Function to spawn an enemy
    void SpawnEnemy()
    {
        Transform SpawnPoint = GetRandomTransform(SpawnPoints);

        if (SpawnPoint != null)
        {
            // Spawn the enemy object
            GameObject EnemyGO = EnemyPool.GetEnemy(SpawnPoint.position, Quaternion.identity);
            EnemyGO.GetComponent<EnemyController>().waveManager = this;

            // Update the enemy count
            TargetsAlive++;
            TargetsNeeded--;
            UIManager.SetCurrentAliveHUD(TargetsAlive);
        }
    }

    public void UpdateScore(int score)
    {
        UIManager.UpdateScoreText(score);
    }

    public void KilledEnemy()
    {
        if (TargetsAlive > 0)
        {
            TargetsAlive--;
            UIManager.SetCurrentAliveHUD(TargetsAlive);

            // After you kill an ememy, check if the targets spawned for that wave reaches 0
            if (TargetsNeeded == 0 && TargetsAlive == 0)
            {
                // Update targets needed to spawn
                TargetsNeeded = TargetsPerWave;
                // Restart countdown
                StartCountdown = TimeBeforeNextWave;
                // Start a new wave
                EndWave = false;
            }
        }
    }

    void UpdateCountdown()
    {
        // Update countdown value
        if (EndWave == false)
        {
            // Update countdown by time
            StartCountdown -= Time.deltaTime;

            // Clamp countdown to 0
            StartCountdown = Mathf.Clamp(StartCountdown, 0f, Mathf.Infinity);
        }
    }

    Transform GetRandomTransform(Transform[] array)
    {
        if (array == null || array.Length == 0)
        {
            Debug.Log("Array is null or empty!");
            return null;
        }

        int index = Random.Range(0, array.Length);

        return array[index];
    }
}