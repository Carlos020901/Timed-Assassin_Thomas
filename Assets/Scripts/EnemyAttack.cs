
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float attackDamage = 25f;
    public float attackCooldown = 1.5f;
    public float attackRange = 2f;

    private float nextAttackTime = 0f;
    private Transform player;
    private HealthManager playerHealth;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<HealthManager>();
        }
    }

    void Update()
    {
        if (player == null || playerHealth == null)
            return;

        float distance = Vector3.Distance(
            transform.position, player.position
        );

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            playerHealth.TakeDamage(attackDamage);
            nextAttackTime = Time.time + attackCooldown;

            Debug.Log("Enemy damaged player!");
        }
    }
}
