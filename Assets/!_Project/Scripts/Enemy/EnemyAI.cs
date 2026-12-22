using UnityEngine;

// Обычный зомби: замечает игрока, преследует, бьёт в ближнем бою.
// Движение через CharacterController, анимация через Animator (параметр Speed, триггер Attack).
[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    [Header("Цель и дистанции")]
    public Transform player;          // цель преследования
    public float chaseRange = 8f;     // дальше этого — зомби не видит игрока и стоит
    public float attackRange = 1.8f;  // ближе этого — начинает атаковать
    public float moveSpeed = 2.5f;    // скорость бега к игроку
    public float turnSpeed = 8f;      // скорость поворота к игроку (рад/с на глаз)
    public float gravity = -9.81f;

    [Header("Атака")]
    public float attackDuration = 1.5f;  // длина анимации атаки в секундах (задаёт темп ударов)

    CharacterController controller;   // компонент движения (коллизии + капсула)
    Animator animator;                // анимации зомби
    float verticalVelocity;           // текущая вертикальная скорость (для гравитации)
    float attackTimer;                // сколько ещё длится замах атаки
    float nextLog;                    // заглушка под периодический дебаг-лог

    public float health = 30f;        // здоровье зомби

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        // Автоприземление: ищем пол под собой и ставим низ капсулы на него.
        // Луч стартуем ВЫШЕ зомби — изнутри пола луч поверхность не видит
        // (Physics.QueryTriggerInteraction тут не при чём: рейкаст, начавшийся
        // внутри коллайдера, просто не находит его поверхность).
        if (Physics.Raycast(transform.position + Vector3.up * 3f, Vector3.down, out RaycastHit hit, 50f))
        {
            // вычисляем мировую координату низа капсулы (центр минус половина высоты)
            float bottomY = transform.position.y + controller.center.y - controller.height / 2f;
            // поднимаем/опускаем зомби так, чтобы низ капсулы встал на пол + 2 см запаса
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
        // Пивот модели обычно в ногах или у пола, но если модель «висит» на анимации,
        // луч от пивота может уйти под пол. Считаем реальную точку низа капсулы
        // и пускаем из неё короткий луч вниз: есть поверхность — стоим на земле.
        Vector3 bottom = transform.position + controller.center
                       + Vector3.down * (controller.height / 2f - 0.15f);
        bool onGround = Physics.Raycast(bottom, Vector3.down, 0.35f);

        if (onGround && verticalVelocity < 0)
            verticalVelocity = -2f;   // прижимаем к земле, чтобы не «дрожал» в воздухе
        else
            verticalVelocity += gravity * Time.deltaTime; // свободное падение
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);

        // --- ТАЙМЕР АТАКИ ---
        // Пока атака играет, зомби стоит на месте и не начинает новую
        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0;               // игнорируем высоту — двигаемся только по горизонтали
        float dist = toPlayer.magnitude;

        // --- ЛОГИКА СОСТОЯНИЙ ---
        if (attackTimer > 0f)
        {
            // атака играет — стоим на месте
            animator.SetFloat("Speed", 0f);
        }
        else
        {
            // поворачиваемся лицом к игроку (плавно, с учётом кадра)
            if (toPlayer.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(toPlayer);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, look, turnSpeed * Time.deltaTime);
            }

            if (dist <= attackRange)
            {
                // вплотную — бьём: триггер анимации + заморозка на время анимации
                animator.SetTrigger("Attack");
                attackTimer = attackDuration;
            }
            else if (dist <= chaseRange)
            {
                // игрок в зоне видимости — бежим к нему
                controller.Move(toPlayer.normalized * moveSpeed * Time.deltaTime);
                animator.SetFloat("Speed", 1f);
            }
            else
            {
                // далеко — стоим, анимация покоя
                animator.SetFloat("Speed", 0f);
            }
        }

        // периодический лог (сейчас пустой) — раз в полсекунды
        if (Time.time - nextLog > 0.5f)
        {
            nextLog = Time.time;
        }
    }

    // Повесить как Animation Event на кадр удара — когда будет урон
    // (сейчас только лог; сюда добавим PlayerBuffs.TakeDamage)
    public void DealDamage()
    {
        if (Vector3.Distance(player.position, transform.position) <= attackRange + 0.5f)
            Debug.Log("Игрок получил урон!");
    }

    // Вызывается пулями через SendMessageUpwards("TakeDamage", ...)
    public void TakeDamage(float dmg)
    {
        health -= dmg;
        if (health <= 0f)
        {
            LootDropper.TryDrop(transform.position); // шанс выпадения бонуса
            Destroy(gameObject);
        }
    }
}
