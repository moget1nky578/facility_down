using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class StealthVisibility : MonoBehaviour
{
    [Header("Настройки видимости")]
    [SerializeField] private LayerMask obstacleLayer; // Слой стен (Obstacle)
    [SerializeField] private float fadeSpeed = 12f;   // Скорость плавного проявления/исчезновения

    private SpriteRenderer spriteRenderer;
    private Transform playerTransform;
    private FieldOfView playerFOV;
    private float currentAlpha = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetAlpha(0f); // На старте объект полностью скрыт
    }

    private void Start()
    {
        // Находим локального игрока и его компонент FieldOfView на сцене
        PlayerInputHandler player = FindFirstObjectByType<PlayerInputHandler>();
        if (player != null)
        {
            playerTransform = player.transform;
            playerFOV = player.GetComponentInChildren<FieldOfView>();
        }
    }

    private void LateUpdate()
    {
        if (playerTransform == null) return;

        bool isVisible = CheckIfInPlayerFOV();
        float targetAlpha = isVisible ? 1f : 0f;

        // Плавно меняем прозрачность, чтобы враг не мигал резко на границе угла
        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, fadeSpeed * Time.deltaTime);
        SetAlpha(currentAlpha);
    }

    private bool CheckIfInPlayerFOV()
    {
        float maxDist = playerFOV != null ? playerFOV.ViewDistance : 12f;
        float maxAngle = playerFOV != null ? playerFOV.ViewAngle : 95f;

        Vector2 dirToTarget = (Vector2)transform.position - (Vector2)playerTransform.position;
        float distance = dirToTarget.magnitude;

        // 1. Проверка дистанции (если стоит в упор < 1.5м, считаем, что игрок чувствует его рядом)
        if (distance > maxDist)
            return false;

        // 2. Проверка угла конуса (playerTransform.right — направление взгляда игрока)
        float angleToTarget = Vector2.Angle(playerTransform.right, dirToTarget.normalized);
        if (angleToTarget > maxAngle * 0.5f && distance > 1.5f)
            return false;

        // 3. Проверка преград: пускаем отрезок от игрока до врага по слою стен
        RaycastHit2D wallHit = Physics2D.Linecast(playerTransform.position, transform.position, obstacleLayer);
        if (wallHit.collider != null)
            return false;

        return true;
    }

    private void SetAlpha(float alpha)
    {
        Color c = spriteRenderer.color;
        c.a = alpha;
        spriteRenderer.color = c;
    }
}
