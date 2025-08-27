using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("References")]
    public WaveManager WaveManager;
    public EnemyPool EnemyPool;
    public AudioManager AudioManager;
    public Transform target;

    [Header("General")]
    public int Health = 100;
    public int Score;
    [Tooltip("Private")]
    private NavMeshAgent SelfAgent;

    // Bool values
    public bool chaseTarget = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelfAgent = this.transform.GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        AudioManager = FindAnyObjectByType<AudioManager>();
        Score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            if (chaseTarget == true)
            {
                SelfAgent.SetDestination(target.position);
            }
            else
                SelfAgent.SetDestination(this.transform.position);
        }
    }

    public void TakeDamage(int damage, bool headShot)
    {
        Health -= damage;

        if (headShot)
        {
            AudioManager.Instance.Play("Headshot"); // guaranteed to go through the singleton
            Score =+ 50;
            WaveManager.UpdateScore(Score);
        }
        else
        {
            AudioManager.Instance.Play("Hit"); // guaranteed to go through the singleton
            Score = +20;
            WaveManager.UpdateScore(Score);
        }

        // Only call Die() once, after audio triggers
        if (Health <= 0)
        {
            Die();
        }
    }


    public void Die()
    {
        Score = 0;
        EnemyPool.Instance.ReturnEnemy(gameObject);
        WaveManager.KilledEnemy();
    }

    void OnDisable()
    {
        // Reset state for next reuse
        Health = 100;
    }
}
