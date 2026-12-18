
using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour
{
    [Header("Explosion Settings")]
    public GameObject explosionEffect;
    public AudioClip explosionSound;

    public float explosionRadius = 8f;
    public int explosionDamage = 50;

    private bool hasExploded = false;

    public void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;

        Debug.Log("Barrel exploded!");

        // Create visual effect
        if (explosionEffect != null)
        {
            Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );
        }

        // Play explosion sound
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(
                explosionSound,
                transform.position
            );
        }

        // Find nearby enemies
        Collider[] nearbyObjects = Physics.OverlapSphere(
            transform.position,
            explosionRadius
        );

        foreach (Collider nearbyObject in nearbyObjects)
        {
            EnemyHealth enemy =
                nearbyObject.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(explosionDamage);
                Debug.Log("Enemy damaged by explosion!");
            }
        }

        Destroy(gameObject);
    }

    // Show explosion radius in Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
