using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerAim : MonoBehaviour
{
    [Header("Настройки поворота")]
    [SerializeField] private float angleOffset = 0f;

    private Rigidbody2D rb;
    private PlayerInputHandler input;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInputHandler>();
    }

    private void FixedUpdate()
    {
        Vector2 lookDirection = input.MouseWorldPos - rb.position;
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        rb.rotation = angle + angleOffset;
    }
}
