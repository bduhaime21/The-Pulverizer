using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Needed References")]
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
    private AudioManager audioManager;
    private Animator targetAnimator;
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
        audioManager = GetComponent<AudioManager>();
        targetAnimator = GetComponent<Animator>();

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
                targetAnimator.SetBool("Walk Forward", true);
            }
            else 
            {
                selfAgent.SetDestination(this.transform.position);
                targetAnimator.SetBool("Walk Forward", false);
            }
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
        chaseTarget = false;

        if (enemyPool != null)
        {
            EnemyPool.Instance.ReturnEnemy(gameObject);
        }

        if (waveManager != null)
        {
            waveManager.KilledEnemy();
        }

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
}
