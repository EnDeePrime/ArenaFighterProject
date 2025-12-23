using System.Collections;
using UnityEngine;
using StarterAssets; 

public class HealthSystem : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] float maxHealth = 100f;
    float currentHealth;

    [Header("References")]
    [SerializeField] Animator animator;
    [SerializeField] GameObject hitVFX;
    [SerializeField] GameObject ragdoll;

    [Header("Flinch Settings")]
    [SerializeField] float flinchDuration = 0.3f; 

    StarterAssets.ThirdPersonController controller;

    void Start()
    {
        currentHealth = maxHealth;
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        controller = GetComponent<StarterAssets.ThirdPersonController>();
    }

  
    public void TakeDamage(float damageAmount, Vector3 hitPosition)
    {
        currentHealth -= damageAmount;

       
        if (hitVFX != null)
        {
            GameObject hit = Instantiate(hitVFX, hitPosition, Quaternion.identity);
            Destroy(hit, 3f);
        }

        if (animator != null)
        {
            animator.SetTrigger("damage");
        }

        if (CameraShake.Instance != null)
       

        if (controller != null)
            StartCoroutine(FlinchMovement());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator FlinchMovement()
    {
        if (controller != null)
        {
            controller.enabled = false;
            yield return new WaitForSeconds(flinchDuration);
            controller.enabled = true;
        }
    }

    void Die()
    {
   
        if (ragdoll != null)
        {
            Instantiate(ragdoll, transform.position, transform.rotation);
        }

      
        Destroy(gameObject);
    }
}
