using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.Rendering.DebugUI;

public class EnemyController : MonoBehaviour
{
    [Header("Static References")]
    public AudioManager audioManager;
    public Animator targetAnimator;
    public WaveManager waveManager;
    public EnemyPool enemyPool;

    [Header("General")]
    public int health = 100;
    public int critBonus = 20;
    public int score;

    public NavMeshAgent Agent { get => selfAgent; }
    public bool chaseTarget = true;

    /*------------------------
         *** PRIVATE ***
    ------------------------*/
    private GameObject player;
    private StateMachine stateMachine;
    private NavMeshAgent selfAgent;
    private bool isDead;

    [SerializeField]
    private string currentState;

    // Called before the first execution
    void Start()
    {
        stateMachine = GetComponent<StateMachine>();
        selfAgent = GetComponent<NavMeshAgent>();
        stateMachine.Inititalize();

        player = GameObject.FindGameObjectWithTag("Player");

        score = 0;
        isDead = false;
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

    // Apply damage to object based on the part: Damage(int), crit?(Bool)
    public void TakeDamage(int damage, bool critImpact)
    {
        if (isDead == false)
        {
            health -= damage;

            if (critImpact)
            {
                // Play audio
                PlayAudio("Crit Impact"); // guaranteed to go through the singleton

                // Apply score
                score = +50;
                // Update score
                UpdateScore(score);
            }
            else
            {
                PlayAudio("Normal Impact"); // guaranteed to go through the singleton
                score = +20;
                UpdateScore(score);
            }

            // Only call Die() once, after audio triggers
            if (health <= 0)
            {
                Die();
            }
        }
    }

    public void Die()
    {
        score = 0;
        isDead = true;

        if (enemyPool != null)
        {
            EnemyPool.Instance.ReturnEnemy(gameObject);
        }

        if (waveManager != null)
        {
            waveManager.KilledEnemy();
        }

        StopAgent();
        targetAnimator.SetTrigger("Die");
    }

    void OnDisable()
    {
        // Reset state for next reuse
        health = 100;
    }

    public void PlayAudio(string soundName)
    {
        if (audioManager != null)
        {
            audioManager.Play(soundName); // guaranteed to go through the singleton
        }
    }

    public void UpdateScore(int value)
    {
        if (waveManager != null)
        {
            waveManager.UpdateScore(value);
        }
    }

    public void StopAgent()
    {
        selfAgent.SetDestination(this.transform.position);
    }
}
