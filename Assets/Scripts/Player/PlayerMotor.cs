using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerMotor : MonoBehaviour
{
    [Header("Настройки скорости")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 9f;

    [Header("Анимация")]
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private PlayerInputHandler input;

    // Кэширует ID параметра для оптимизации (чтобы не искать по строке каждый кадр)
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void FixedUpdate()
    {
        float currentSpeed = input.IsSprinting ? sprintSpeed : walkSpeed;
        rb.linearVelocity = input.MoveInput * currentSpeed;

        if (animator != null)
        {
            animator.SetFloat(SpeedHash, rb.linearVelocity.magnitude);
            animator.speed = 1f;
        }
    }
}
