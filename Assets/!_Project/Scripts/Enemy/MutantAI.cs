using UnityEngine;

// Мутант-танк: большой, медленный, живучий, бьёт очень больно.
// Логика та же, что у EnemyAI (замечает -> преследует -> бьёт вплотную),
// но с другими цифрами и своим аниматором BigZombieController.
[RequireComponent(typeof(CharacterController))]
public class MutantAI : MonoBehaviour
{
    [Header("Цель и дистанции")]
    public Transform player;          // цель преследования
    public float chaseRange = 10f;    // мутант крупный — замечает чуть дальше обычного зомби
    public float attackRange = 2.2f;  // больше обычного зомби: у него длинные руки
    public float moveSpeed = 1.2f;    // вдвое медленнее обычного зомби — его можно обгонять
    public float turnSpeed = 4f;      // поворачивается лениво, туша тяжёлая
    public float gravity = -9.81f;

    [Header("Атака")]
    public float attackDuration = 2f; // у мутанта размашистый удар — анимация дольше обычного
    public float attackDamage = 35f;  // очень больно: три удара — и игрока нет

    [Header("Здоровье")]
    public float health = 100f;       // десять выстрелов винтовки или два полных магазина дробовика

    CharacterController controller;   // компонент движения (коллизии + капсула)
    Animator animator;                // анимации мутанта (BigZombieController)
    float verticalVelocity;           // текущая вертикальная скорость (для гравитации)
    float attackTimer;                // сколько ещё длится замах атаки

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        // Автоприземление: ищем пол под собой и ставим низ капсулы на него.
        // Луч стартуем ВЫШЕ мутанта — изнутри пола луч поверхность не видит
        // (рейкаст, начавшийся внутри коллайдера, не находит его поверхность).
        if (Physics.Raycast(transform.position + Vector3.up * 3f, Vector3.down, out RaycastHit hit, 50f))
        {
            // вычисляем мировую координату низа капсулы (центр минус половина высоты)
            float bottomY = transform.position.y + controller.center.y - controller.height / 2f;
            // поднимаем/опускаем мутанта так, чтобы низ капсулы встал на пол + 2 см запаса
            transform.position += Vector3.up * (hit.point.y - bottomY + 0.02f);
        }
        else
        {
            Debug.LogWarning("Пол под мутантом не найден!");
        }
    }

    void Update()
    {
        if (player == null) return;

        // --- ГРАВИТАЦИЯ: луч из НИЗА КАПСУЛЫ, а не из пивота ---
        // Пивот большой модели может висеть высоко, луч от него уйдёт под пол.
        // Считаем реальную точку низа капсулы и проверяем землю из неё.
        Vector3 bottom = transform.position + controller.center
                       + Vector3.down * (controller.height / 2f - 0.15f);
        bool onGround = Physics.Raycast(bottom, Vector3.down, 0.35f);

        if (onGround && verticalVelocity < 0)
            verticalVelocity = -2f;   // прижимаем к земле, чтобы не «дрожал» в воздухе
        else
            verticalVelocity += gravity * Time.deltaTime; // свободное падение
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);

        // --- ТАЙМЕР АТАКИ ---
        // Пока удар играет, мутант стоит на месте и не начинает новый
        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0;               // игнорируем высоту — двигаемся только по горизонтали
        float dist = toPlayer.magnitude;

        // --- ЛОГИКА СОСТОЯНИЙ ---
        if (attackTimer > 0f)
        {
            // удар играет — стоим на месте, замах не прерываем
            animator.SetFloat("Speed", 0f);
        }
        else
        {
            // поворачиваемся лицом к игроку (медленно — туша неповоротливая)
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
                // игрок в зоне видимости — медленно догоняем
                controller.Move(toPlayer.normalized * moveSpeed * Time.deltaTime);
                animator.SetFloat("Speed", 1f);
            }
            else
            {
                // далеко — стоим, анимация покоя (у мутанта это Breathing Idle)
                animator.SetFloat("Speed", 0f);
            }
        }
    }

    // Повесить как Animation Event на кадр удара — момент, когда рука касается игрока.
    // Проверяем дистанцию в САМ момент удара: если игрок отбежал во время замаха — промах.
    public void DealDamage()
    {
        var buffs = PlayerBuffs.Instance;
        if (buffs == null) return;

        if (Vector3.Distance(buffs.transform.position, transform.position) <= attackRange + 0.5f)
        {
            buffs.TakeDamage(attackDamage); // защита игрока учитывается внутри PlayerBuffs
            Debug.Log($"Мутант ударил игрока: {attackDamage}");
        }
    }

    // Вызывается пулями через SendMessageUpwards("TakeDamage", ...)
    public void TakeDamage(float dmg)
    {
        health -= dmg;
        if (health <= 0f)
        {
            LootDropper.TryDrop(transform.position); // мутант тоже дропает бонусы
            Destroy(gameObject);
        }
    }
}
