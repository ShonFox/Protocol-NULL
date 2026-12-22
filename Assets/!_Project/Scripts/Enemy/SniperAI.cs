using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SniperAI : MonoBehaviour
{
    [Header("Здоровье")]
    public float health = 50f;           // поживучее обычного зомби

    [Header("Обнаружение и дистанция")]
    public float detectionRange = 15f;   // замечает игрока с 15 метров
    public float attackRange = 10f;      // на какой дистанции встаёт и кидает

    [Header("Движение")]
    public float moveSpeed = 2.5f;       // неспешно подкрадывается
    public float gravity = -9.81f;

    [Header("Сгусток яда")]
    public float throwCooldown = 2.5f;   // секунд между бросками
    public float orbSpawnDelay = 0.5f;   // сколько сгусток растёт в руке до вылета
    public float orbDamage = 15f;
    public float orbSpeed = 10f;         // медленно — можно увернуться
    public float orbRange = 25f;
    public float orbSize = 0.35f;        // диаметр сгустка

    [Header("Анимация")]
    public Animator animator;            // "Speed" для бега, "Attack" перед броском

    CharacterController controller;
    Transform rightHand;                 // кость правой руки
    GameObject heldOrb;                  // сгусток, зреющий в руке
    float verticalVelocity;
    float cooldownLeft;
    Transform player;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        var buffs = PlayerBuffs.Instance;
        if (buffs != null) player = buffs.transform;
        if (animator == null) animator = GetComponentInChildren<Animator>();

        // находим правую руку (риг humanoid)
        if (animator != null && animator.avatar != null)
            rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > detectionRange) return; // не заметил — стоит

        // развернуться к игроку
        Vector3 look = player.position - transform.position;
        look.y = 0f;
        if (look.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 5f);

        float moving;
        if (dist > attackRange)
        {
            // подойти на дистанцию атаки
            Vector3 dir = look.normalized;

            if (controller.isGrounded) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
            Vector3 motion = dir * moveSpeed + Vector3.up * verticalVelocity;
            controller.Move(motion * Time.deltaTime);

            moving = 1f;
        }
        else
        {
            moving = 0f;

            cooldownLeft -= Time.deltaTime;
            if (cooldownLeft <= 0f)
            {
                cooldownLeft = throwCooldown;
                Throw();
            }
        }

        if (animator != null) animator.SetFloat("Speed", moving);
    }

    void Throw()
    {
        if (animator != null) animator.SetTrigger("Attack");

        // сгусток появляется в правой руке и зреет там до вылета
        heldOrb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        heldOrb.name = "PoisonOrb";

        var col = heldOrb.GetComponent<Collider>();
        if (col != null) Object.Destroy(col); // пока в руке — не должен ни во что тыкаться

        if (rightHand != null)
        {
            heldOrb.transform.SetParent(rightHand, false);
            heldOrb.transform.localPosition = Vector3.zero;      // прямо в ладони
            heldOrb.transform.localScale = Vector3.one * orbSize * 0.6f; // в руке поменьше
        }
        else
        {
            // рука не нашлась — старая схема, спавн у груди
            heldOrb.transform.position = transform.position + Vector3.up * 1.2f;
            heldOrb.transform.localScale = Vector3.one * orbSize * 0.6f;
        }

        // вылет в момент выпуска заряда в анимации
        Invoke(nameof(ReleaseOrb), orbSpawnDelay);
    }

    void ReleaseOrb()
    {
        if (heldOrb == null) return;
        if (player == null) { Destroy(heldOrb); return; }

        // открепляем от руки, сохраняя мировую позицию
        heldOrb.transform.SetParent(null, true);
        heldOrb.transform.localScale = Vector3.one * orbSize; // на воле — полный размер

        Vector3 dir = player.position + Vector3.up * 1f - heldOrb.transform.position;
        dir.y = 0f;
        dir.Normalize();
        heldOrb.transform.rotation = Quaternion.LookRotation(dir);

        heldOrb.AddComponent<PoisonOrb>().Init(orbDamage, orbSpeed, orbRange, transform);
        heldOrb = null; // дальше он живёт своей жизнью
    }

    public void TakeDamage(float dmg)
    {
        health -= dmg;
        if (health <= 0f)
        {
            LootDropper.TryDrop(transform.position);
            Destroy(gameObject); // Invoke умрёт вместе со снайпером — недоброшенный сгусток исчезнет
        }
    }
}
