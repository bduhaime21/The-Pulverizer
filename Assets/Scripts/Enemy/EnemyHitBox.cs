using UnityEngine;

// Used for applying damaged based on what part of the object collided with

public class EnemyHitBox : MonoBehaviour
{
    public enum HitType { Crit, Normal }
    public HitType hitType;

    /*------------------------
         *** PRIVATE ***
    ------------------------*/
    private EnemyController enemy;

    // Before Start
    void Awake()
    {
        // Get EnemyController from attached parent
        enemy = GetComponentInParent<EnemyController>();
    }

    // When an object collides into this
    public void OnHit()
    {
        // If the type is a crit
        if (hitType == HitType.Crit)
        {
            // Call function on EnenmyController
            enemy.TakeDamage(60, true); // true = headshot
        }
        else
        {
            // Call function on EnenmyController
            enemy.TakeDamage(20, false); // false = body
        }
    }
}
