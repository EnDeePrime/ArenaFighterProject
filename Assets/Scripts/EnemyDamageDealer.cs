using UnityEngine;

public class EnemyDamageDealer : MonoBehaviour
{
    [SerializeField]  int weaponDamage = 25;
    [SerializeField] Animator animator;

    private Collider hitboxCollider;
    private bool hasDealtDamage;

    void Start()
    {
        hitboxCollider = GetComponent<Collider>();
        if (hitboxCollider == null)
            Debug.LogError("No collider found on " + gameObject.name);
        hitboxCollider.isTrigger = true;
        hitboxCollider.enabled = false;
        hasDealtDamage = false;
    }

    void Update()
    {
        bool isAttacking = animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack");
        hitboxCollider.enabled = isAttacking;

        if (!isAttacking)
            hasDealtDamage = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!hitboxCollider.enabled || hasDealtDamage) return;

        if (other.CompareTag("Player"))
        {
            HealthSystem health = other.GetComponentInParent<HealthSystem>();
            if (health != null)
            {
                Vector3 hitPoint = other.ClosestPoint(transform.position);
                health.TakeDamage(weaponDamage, hitPoint);
                hasDealtDamage = true;
            }
        }
    }


    private void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box != null)
        {
            Gizmos.color = Color.red;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
