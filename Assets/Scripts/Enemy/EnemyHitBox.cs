using UnityEngine;

public class EnemyHitBox : MonoBehaviour
{
    public enum HitType { Head, Body }
    public HitType hitType;

    private EnemyController enemy;

    void Awake()
    {
        enemy = GetComponentInParent<EnemyController>();
    }

    public void OnHit()
    {
        if (hitType == HitType.Head)
        {
            enemy.TakeDamage(60, true); // true = headshot
        }
        else
        {
            enemy.TakeDamage(20, false); // false = body
        }
    }
}
