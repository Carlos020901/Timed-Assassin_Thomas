
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 40f;
    public float lifetime = 3f;
    public int damage = 25;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the bullet hits an explosive barrel
        ExplosiveBarrel barrel =
            other.GetComponentInParent<ExplosiveBarrel>();

        if (barrel != null)
        {
            barrel.Explode();
            Destroy(gameObject);
            return;
        }

        // Check if the bullet hits an enemy
        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Debug.Log("Enemy hit!");
        }

        Destroy(gameObject);
    }
}
