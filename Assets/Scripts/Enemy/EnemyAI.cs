using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    [Header("Движение и обзор")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float stopDistance = 1.2f; // Дистанция остановки перед игроком

    [Header("Атака")]
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private LayerMask targetLayer; // Слой игрока (Player)
    [SerializeField] private LayerMask obstacleLayer;

    private Rigidbody2D rb;
    private Health health;
    private Transform target;
    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDied -= HandleDeath;
    }

    private void Update()
    {
        if (health.IsDead) return;

        // Ищет ближайшего игрока в радиусе обзора
        FindTarget();

        if (target != null)
        {
            float distance = Vector2.Distance(rb.position, target.position);

            // Если подошли вплотную и кулдаун прошёл - бьёт игрока
            if (distance <= stopDistance + 0.3f && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                AttackTarget();
            }
        }
    }

    private void FixedUpdate()
    {
        if (health.IsDead || target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        float distance = Vector2.Distance(rb.position, target.position);

        // Поворачиваем врага к игроку
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rb.rotation = angle;

        // Идет к игроку, пока не подойдет на дистанцию удара
        if (distance > stopDistance)
        {
            rb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void FindTarget()
    {
        Collider2D hit = Physics2D.OverlapCircle(rb.position, detectionRange, targetLayer);

        if (hit != null)
        {
            // Пускаем проверочный отрезок от врага до игрока по слою стен
            RaycastHit2D wallHit = Physics2D.Linecast(rb.position, hit.transform.position, obstacleLayer);

            // Если на пути отрезка НЕТ стены — враг видит игрока!
            if (wallHit.collider == null)
            {
                target = hit.transform;
                return;
            }
        }

        target = null; // Игрок вне радиуса или спрятался за стеной
    }

    private void AttackTarget()
    {
        IDamageable damageable = target.GetComponentInParent<IDamageable>();
        if (damageable != null)
        {
            DamageInfo info = new DamageInfo
            {
                BaseDamage = attackDamage,
                Attacker = gameObject,
                AttackerTeamId = health.TeamId,
                FFMode = FriendlyFireMode.Off,
                SoftFFMultiplier = 0f
            };
            damageable.TakeDamage(info);
        }
    }

    private void HandleDeath()
    {
        rb.linearVelocity = Vector2.zero;
        // Пока просто удаляю объект врага при смерти (позже заменю на труп с лутом)
        Destroy(gameObject);
    }
}