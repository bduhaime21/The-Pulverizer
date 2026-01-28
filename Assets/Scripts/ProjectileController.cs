using System.Collections;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    [Header("Static References")]
    public GameObject ImpactVFX;

    [Header("General")]
    public float MaxLifeTime = 2f;

    [Tooltip("Private")]
    public int ProjectileVelocity = 250;
    private int projectileDamage;

    /*------------------------
         *** PRIVATE ***
    ------------------------*/
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        // Move bullet forward
        rb.AddForce(transform.forward.normalized * ProjectileVelocity);
    }

    private void OnEnable()
    {
        StartCoroutine(DestroyProjectileAfterTime());
    }

    private IEnumerator DestroyProjectileAfterTime()
    {
        yield return new WaitForSeconds(MaxLifeTime);
        DestroyProjectile();
    }

    // When the bullet collides with the enemy hitbox
    void OnCollisionEnter(Collision collision)
    {
        EnemyHitBox hitbox = collision.gameObject.GetComponent<EnemyHitBox>();
        //Debug.Log("Hit object: " + collision.gameObject.name);    // Print out hit object

        if (hitbox != null)
        {
            // Call the function on the EnemyHitBox component
            hitbox.OnHit(projectileDamage);
        }

        // Visual/impact effect
        OnHit(collision.contacts[0].point, collision.contacts[0].normal);
    }

    void OnHit(Vector3 hitPoint, Vector3 hitNormal)
    {
        if (ImpactVFX != null)
        {
            GameObject fx = Instantiate(ImpactVFX, hitPoint, Quaternion.LookRotation(hitNormal));
            Destroy(fx, 1f);
        }

        // Add damage here
        DestroyProjectile();
    }

    void DestroyProjectile()
    {
        Destroy(gameObject);
    }

    public void SetProjectileDamage(int damage)
    {
        projectileDamage = damage;
    }
}
