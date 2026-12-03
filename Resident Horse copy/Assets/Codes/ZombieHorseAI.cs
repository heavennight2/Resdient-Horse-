
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ZombieHorseAI : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Movement")]
    public float detectionRange = 30f;
    public float chaseSpeed = 2f;
    public float rotationSpeed = 150f;

    [Header("Attack")]
    public float attackRange = 3.5f;
    public float attackCooldown = 1.5f;
    public int damage = 1;

    private CharacterController controller;
    private PlayerHealth playerHealth;
    private ZombieSound zombieSound;

    private float verticalVelocity;
    private float nextAttackTime;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        zombieSound = GetComponent<ZombieSound>();

        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }

        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (player == null || Time.timeScale == 0f)
            return;

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0;

        float distance = direction.magnitude;
        Vector3 movement = Vector3.zero;

        if (distance <= detectionRange)
        {
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(direction);

                transform.rotation =
                    Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation,
                        rotationSpeed * Time.deltaTime
                    );
            }

            if (distance > attackRange)
            {
                movement = transform.forward * chaseSpeed;
            }
            else
            {
                Attack();
            }
        }

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += Physics.gravity.y * Time.deltaTime;

        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }

    void Attack()
    {
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;

        if (playerHealth != null)
        {
            if (zombieSound != null)
                zombieSound.PlayAttack();

            playerHealth.TakeDamage(damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position, attackRange);
    }
}
