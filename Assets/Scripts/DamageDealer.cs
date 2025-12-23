using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] float weaponDamage = 1f;
    [SerializeField] float hitCooldown = 1f;

    Collider col;
    bool canHit = true;

    void Awake()
    {
        col = GetComponent<Collider>();
        col.isTrigger = true;
        col.enabled = false;
    }

    public void EnableHitbox()
    {
        canHit = true;
        col.enabled = true;
    }

    public void DisableHitbox()
    {
        col.enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!canHit) return;

        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy == null) return;

        Vector3 hitPoint = other.ClosestPoint(transform.position);
        enemy.TakeDamage(weaponDamage, hitPoint);

        canHit = false;
        Invoke(nameof(ResetHit), hitCooldown);
    }

    void ResetHit()
    {
        canHit = true;
    }
}
