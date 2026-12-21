using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 8f;
    public float attackRange = 1.8f;
    public float moveSpeed = 2.5f;
    public float turnSpeed = 8f;
    public float gravity = -9.81f;

    [Header("Атака")]
    public float attackDuration = 1.5f;  // длина анимации атаки в секундах

    CharacterController controller;
    Animator animator;
    float verticalVelocity;
    float attackTimer;
    float nextLog;

    public float health = 30f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        // автоприземление: ищем пол под собой и ставим низ капсулы на него
        // луч стартуем ВЫШЕ зомби — изнутри пола луч поверхность не видит
        if (Physics.Raycast(transform.position + Vector3.up * 3f, Vector3.down, out RaycastHit hit, 50f))
        {
            float bottomY = transform.position.y + controller.center.y - controller.height / 2f;
            transform.position += Vector3.up * (hit.point.y - bottomY + 0.02f);
        }
        else
        {
            Debug.LogWarning("Пол под зомби не найден!");
        }
    }


    void Update()
    {
        if (player == null) return;

        // --- ГРАВИТАЦИЯ: луч из НИЗА КАПСУЛЫ, а не из пивота ---
        Vector3 bottom = transform.position + controller.center
                       + Vector3.down * (controller.height / 2f - 0.15f);
        bool onGround = Physics.Raycast(bottom, Vector3.down, 0.35f);

        if (onGround && verticalVelocity < 0)
            verticalVelocity = -2f;
        else
            verticalVelocity += gravity * Time.deltaTime;
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);

        // --- ТАЙМЕР АТАКИ ---
        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0;
        float dist = toPlayer.magnitude;

        // --- ЛОГИКА СОСТОЯНИЙ ---
        if (attackTimer > 0f)
        {
            // атака играет — стоим на месте
            animator.SetFloat("Speed", 0f);
        }
        else
        {
            if (toPlayer.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(toPlayer);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, look, turnSpeed * Time.deltaTime);
            }

            if (dist <= attackRange)
            {
                animator.SetTrigger("Attack");
                attackTimer = attackDuration;
            }
            else if (dist <= chaseRange)
            {
                controller.Move(toPlayer.normalized * moveSpeed * Time.deltaTime);
                animator.SetFloat("Speed", 1f);
            }
            else
            {
                animator.SetFloat("Speed", 0f);
            }
        }
        if (Time.time - nextLog > 0.5f)
        {
            nextLog = Time.time;
        }
    }

    // Повесить как Animation Event на кадр удара — когда будет урон
    public void DealDamage()
    {
        if (Vector3.Distance(player.position, transform.position) <= attackRange + 0.5f)
            Debug.Log("Игрок получил урон!");
    }

    public void TakeDamage(float dmg)
    {
        health -= dmg;
        if (health <= 0f)
        {
            LootDropper.TryDrop(transform.position);
            Destroy(gameObject);
        }
    }

}
