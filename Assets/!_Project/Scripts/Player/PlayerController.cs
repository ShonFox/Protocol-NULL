using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 4f;
    public float gravity = -9.815f;

    [Header("Для тестов без пола")]
    public bool useGravity = true;
    public bool virtualFloor = true;

    CharacterController controller;
    Animator animator;
    float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        // Ищем Animator на дочернем объекте (на Ch44)
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal"); // A/D
        float y = Input.GetAxisRaw("Vertical");   // W/S

        // 1. Сначала вычисляем вектор движения (ОБЯЗАТЕЛЬНО до использования)
        Vector3 move = (transform.right * x + transform.forward * y).normalized;

        // 2. Двигаем персонажа
        if (move.magnitude >= 0.1f)
        {
            controller.Move(move * speed * Time.deltaTime * PlayerBuffs.Instance.SpdMult);
        }

        // 3. Гравитация с проверкой земли лучом
        if (useGravity)
        {
            // пивот модели на бёдрах (~1 м над ступнями),
            // капсула кончается на 1 м ниже пивота — лучом достаём чуть дальше
            bool onGround = Physics.Raycast(transform.position, Vector3.down, 1.15f);

            if (onGround && verticalVelocity < 0)
                verticalVelocity = -2f;   // прижимаем к полу
            else
                verticalVelocity += gravity * Time.deltaTime; // падаем

            controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
        }

        // 4. Отправляем данные в Animator (теперь move точно существует!)
        animator.SetFloat("MoveX", x);
        animator.SetFloat("MoveY", y);
        animator.SetFloat("Speed", move.magnitude);
    }
}
