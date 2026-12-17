using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerMotor : MonoBehaviour
{
    [Header("Настройки скорости")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 9f;

    private Rigidbody2D rb;
    private PlayerInputHandler input;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();
    }

    private void FixedUpdate()
    {
        float currentSpeed = input.IsSprinting ? sprintSpeed : walkSpeed;
        rb.linearVelocity = input.MoveInput * currentSpeed;
    }
}
