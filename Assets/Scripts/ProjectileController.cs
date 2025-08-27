using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class ProjectileController : MonoBehaviour
{
    [Header("References")]
    public GameObject ImpactVFX;
    public WeaponController WeaponController;
    public AudioManager AudioManager;
    [Tooltip("Private")]
    private Rigidbody rb;

    [Header("General")]
    public float MaxLifeTime = 2f;
    [Tooltip("Private")]
    public int ProjectileVelocity = 250;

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

    void OnCollisionEnter(Collision collision)
    {
        EnemyHitBox hitbox = collision.gameObject.GetComponent<EnemyHitBox>();
        //Debug.Log("Hit object: " + collision.gameObject.name); // Print out hit object

        if (hitbox != null)
        {
            hitbox.OnHit();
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
}
