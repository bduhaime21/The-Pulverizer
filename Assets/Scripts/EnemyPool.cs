using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance;   // global access point

    [Header("References")]
    public GameObject enemyPrefab;
    public UserInterfaceManager UIManager;              // REF for UI changes

    [Header("General")]
    public int poolSize = 30;
    public int CurrentAlive;

    [Tooltip("Private")]
    private Queue<GameObject> pool = new();

    void Awake()
    {
        Instance = this; // set singleton
    }

    void Start()
    {
        // Pre-instantiate
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(enemyPrefab);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject GetEnemy(Vector3 position, Quaternion rotation)
    {
        if (pool.Count == 0)
        {
            // Optional: expand pool
            GameObject obj = Instantiate(enemyPrefab);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }

        GameObject enemy = pool.Dequeue();
        enemy.transform.SetPositionAndRotation(position, rotation); 
        enemy.SetActive(true);
        CurrentAlive++;
        SetCurrentAlive(CurrentAlive);
        return enemy;
    }

    public void ReturnEnemy(GameObject enemy)
    {
        enemy.SetActive(false);
        pool.Enqueue(enemy);
        CurrentAlive--;
        SetCurrentAlive(CurrentAlive);
    }

    void SetCurrentAlive(int maxAlive)
    {
        if (UserInterfaceManager.Instance != null)
        {
            UserInterfaceManager.Instance.SetCurrentAliveHUD(maxAlive);
        }
    }
}