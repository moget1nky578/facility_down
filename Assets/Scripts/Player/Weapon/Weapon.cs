using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Конфиг оружия")]
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private Transform firePoint;
    [SerializeField] private LayerMask hitLayers;

    [Header("UI Перезарядки")]
    [SerializeField] private ReloadMinigameUI reloadMinigame;

    [Header("Текущий магазин")]
    [SerializeField] private Magazine currentMagazine;

    [Header("Настройки Friendly Fire")]
    [SerializeField] private int ownerTeamId = 1;
    [SerializeField] private FriendlyFireMode friendlyFireMode = FriendlyFireMode.Soft;
    [Range(0f, 1f)]
    [SerializeField] private float softFFMultiplier = 0.25f;

    [Header("Визуал выстрела")]
    [SerializeField] private BulletTracer tracerPrefab;

    private PlayerInputHandler input;
    private PlayerInventory inventory;
    private GameObject ownerRoot;

    private float nextFireTime;
    private int currentFireModeIndex;
    private bool isBursting;

    public WeaponData Data => weaponData;
    public Magazine CurrentMagazine => currentMagazine;
    public FireMode CurrentFireMode => weaponData.availableFireModes[currentFireModeIndex];

    private void Start()
    {
        input = GetComponentInParent<PlayerInputHandler>();
        inventory = GetComponentInParent<PlayerInventory>();
        ownerRoot = input != null ? input.gameObject : transform.root.gameObject;

        if (weaponData != null && (currentMagazine == null || currentMagazine.maxCapacity == 0))
        {
            currentMagazine = new Magazine(
                weaponData.weaponName + " Mag",
                weaponData.compatibleCaliber,
                weaponData.defaultMagCapacity,
                weaponData.defaultMagCapacity
            );
        }
    }

    private void Update()
    {
        if (input.ReloadPressedThisFrame && reloadMinigame != null)
        {
            if (input.IsInMinigame)
            {
                reloadMinigame.CancelReload();
            }
            else if (inventory != null)
            {
                // Ищем в рюкзаке самый полный магазин нужного калибра
                Magazine nextMag = inventory.GetBestMagazine(weaponData.compatibleCaliber);

                if (nextMag != null)
                {
                    reloadMinigame.StartReload(this, input, inventory, nextMag);
                }
                else
                {
                    Debug.Log("В инвентаре нет заряженных магазинов этого калибра!");
                }
            }
            return;
        }

        // Если открыта мини-игра — не стреляем
        if (input.IsInMinigame) return;

        if (weaponData.availableFireModes == null || weaponData.availableFireModes.Length == 0) return;

        switch (CurrentFireMode)
        {
            case FireMode.FullAuto:
                if (input.IsAttacking && Time.time >= nextFireTime)
                {
                    nextFireTime = Time.time + weaponData.fireRate;
                    TryShoot();
                }
                break;

            case FireMode.SemiAuto:
                if (input.AttackPressedThisFrame && Time.time >= nextFireTime)
                {
                    nextFireTime = Time.time + weaponData.fireRate;
                    TryShoot();
                }
                break;

            case FireMode.Burst:
                if (input.AttackPressedThisFrame && Time.time >= nextFireTime)
                {
                    StartCoroutine(FireBurstRoutine());
                }
                break;
        }

    }

    private void TryShoot()
    {
        if (currentMagazine == null || !currentMagazine.TryConsumeAmmo())
        {
            Debug.Log("Магазин пуст");
            return;
        }

        for (int i = 0; i < weaponData.projectilesPerShot; i++)
        {
            FireSingleProjectile();
        }

        Debug.Log($"Выстрел ({CurrentFireMode})! Патронов: {currentMagazine.currentAmmo}/{currentMagazine.maxCapacity}");
    }

    private IEnumerator FireBurstRoutine()
    {
        isBursting = true;

        for (int i = 0; i < weaponData.burstCount; i++)
        {
            if (currentMagazine == null || currentMagazine.currentAmmo <= 0)
            {
                TryShoot();
                break;
            }

            TryShoot();
            yield return new WaitForSeconds(weaponData.fireRate);
        }

        nextFireTime = Time.time + weaponData.fireRate;
        isBursting = false;
    }

    private void FireSingleProjectile()
    {
        float randomSpread = Random.Range(-weaponData.spreadAngle * 0.5f, weaponData.spreadAngle * 0.5f);
        Quaternion spreadRotation = Quaternion.Euler(0f, 0f, randomSpread);
        Vector2 shootDirection = spreadRotation * firePoint.right;

        // По умолчанию считаем, что пуля улетела на максимальную дальность
        Vector2 endPoint = (Vector2)firePoint.position + shootDirection * weaponData.range;

        RaycastHit2D[] hits = Physics2D.RaycastAll(firePoint.position, shootDirection, weaponData.range, hitLayers);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.transform.root.gameObject == ownerRoot)
                continue;

            DamageInfo info = new DamageInfo
            {
                BaseDamage = weaponData.baseDamage,
                Attacker = ownerRoot,
                AttackerTeamId = ownerTeamId,
                FFMode = friendlyFireMode,
                SoftFFMultiplier = softFFMultiplier
            };

            // Ищем интерфейс IDamageable на объекте попадания (или его родителе) и наносим урон!
            IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(info);
            }

            endPoint = hit.point;
            break;
        }

        // Создание визуального следа пули от дула до точки попадания/максимальной дальности
        if (tracerPrefab != null)
        {
            BulletTracer tracer = Instantiate(tracerPrefab, firePoint.position, Quaternion.identity);
            tracer.Init(firePoint.position, endPoint);
        }
    }

    public void CycleFireMode()
    {
        if (weaponData.availableFireModes.Length <= 1) return;

        currentFireModeIndex = (currentFireModeIndex + 1) % weaponData.availableFireModes.Length;
        Debug.Log($"Режим огня: {CurrentFireMode}");
    }

    public Magazine SwapMagazine(Magazine newMagazine)
    {
        if (newMagazine != null && newMagazine.caliber != weaponData.compatibleCaliber)
        {
            Debug.LogWarning("Неподходящий калибр магазина!");
            return newMagazine;
        }

        Magazine oldMagazine = currentMagazine;
        currentMagazine = newMagazine;
        return oldMagazine;
    }
}
