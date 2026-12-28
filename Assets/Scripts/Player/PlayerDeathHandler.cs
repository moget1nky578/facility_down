using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerDeathHandler : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private Health health;
    private PlayerInputHandler input;
    private PlayerMotor motor;
    private PlayerAim aim;
    private Rigidbody2D rb;

    private static readonly int DieHash = Animator.StringToHash("Die");

    private void Awake()
    {
        health = GetComponent<Health>();
        input = GetComponent<PlayerInputHandler>();
        motor = GetComponent<PlayerMotor>();
        aim = GetComponent<PlayerAim>();
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        health.OnDied += OnPlayerDied;
    }

    private void OnDisable()
    {
        health.OnDied -= OnPlayerDied;
    }

    private void OnPlayerDied()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (input != null) input.enabled = false;
        if (motor != null) motor.enabled = false;
        if (aim != null) aim.enabled = false;

        if (animator != null)
            animator.SetTrigger(DieHash);

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = -2;
    }
}
