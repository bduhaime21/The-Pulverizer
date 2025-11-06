using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("References")]
    public WaveManager waveManager;
    public EnemyPool enemyPool;
    public AudioManager audioManager;

    [Header("General")]
    public int health = 100;
    public int score;
    [Tooltip("Private")]
    private GameObject player;
    private StateMachine stateMachine;
    private NavMeshAgent selfAgent;
    public NavMeshAgent Agent { get => selfAgent; }

    [SerializeField]
    private string currentState;

    // Bool values
    public bool chaseTarget = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateMachine = GetComponent<StateMachine>();
        selfAgent = GetComponent<NavMeshAgent>();
        stateMachine.Inititalize();

        audioManager = FindAnyObjectByType<AudioManager>();
        player = GameObject.FindGameObjectWithTag("Player");
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            if (chaseTarget == true)
            {
                selfAgent.SetDestination(player.transform.position);
            }
            else
                selfAgent.SetDestination(this.transform.position);
        }
    }

    public void TakeDamage(int damage, bool headShot)
    {
        health -= damage;

        if (headShot)
        {
            AudioManager.Instance.Play("Headshot"); // guaranteed to go through the singleton
            score =+ 50;
            waveManager.UpdateScore(score);
        }
        else
        {
            AudioManager.Instance.Play("Hit"); // guaranteed to go through the singleton
            score = +20;
            waveManager.UpdateScore(score);
        }

        // Only call Die() once, after audio triggers
        if (health <= 0)
        {
            Die();
        }
    }


    public void Die()
    {
        score = 0;
        EnemyPool.Instance.ReturnEnemy(gameObject);
        waveManager.KilledEnemy();
    }

    void OnDisable()
    {
        // Reset state for next reuse
        health = 100;
    }
}
