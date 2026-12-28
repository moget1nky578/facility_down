using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerMedical : MonoBehaviour
{
    [Header("Шансы получить травму при попадании (0..1)")]
    [Range(0f, 1f)][SerializeField] private float bleedingChance = 0.45f;
    [Range(0f, 1f)][SerializeField] private float fractureChance = 0.25f;
    [Range(0f, 1f)][SerializeField] private float shrapnelChance = 0.30f;

    [Header("Параметры дебаффов")]
    [SerializeField] private float bleedDamagePerSecond = 2f;
    [SerializeField] private float fractureSpeedMultiplier = 0.55f; // Скорость падает до 55%

    private Health health;
    private List<InjuryType> activeInjuries = new List<InjuryType>();

    public Action OnInjuriesChanged;

    public IReadOnlyList<InjuryType> ActiveInjuries => activeInjuries;
    public bool HasInjury(InjuryType type) => activeInjuries.Contains(type);

    // Свойства для PlayerMotor.cs:
    public bool CanSprint => !HasInjury(InjuryType.Fracture);
    public float SpeedMultiplier => HasInjury(InjuryType.Fracture) ? fractureSpeedMultiplier : 1f;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnDamaged += HandleHitReceived;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleHitReceived;
    }

    private void Update()
    {
        if (health.IsDead) return;

        // Если есть кровотечение — каждую секунду снимаем HP
        if (HasInjury(InjuryType.Bleeding))
        {
            health.ApplyDirectDamage(bleedDamagePerSecond * Time.deltaTime);
        }
    }

    // Вызывается автоматически при каждом попадании по игроку
    private void HandleHitReceived(DamageInfo info)
    {
        if (UnityEngine.Random.value <= bleedingChance)
            AddInjury(InjuryType.Bleeding);

        if (UnityEngine.Random.value <= fractureChance)
            AddInjury(InjuryType.Fracture);

        if (UnityEngine.Random.value <= shrapnelChance)
            AddInjury(InjuryType.Shrapnel);
    }

    public void AddInjury(InjuryType injury)
    {
        if (injury == InjuryType.None || activeInjuries.Contains(injury))
            return;

        activeInjuries.Add(injury);
        OnInjuriesChanged?.Invoke();
        Debug.LogWarning($"Получена травма: {injury}!");
    }

    // Проверка, можно ли сейчас применить конкретный медикамент
    public bool CanUseMedicalItem(ItemData item, out string failReason)
    {
        failReason = "";

        if (item == null || item.category != ItemCategory.Medical)
        {
            failReason = "Это не медикамент";
            return false;
        }

        // Важная механика: нельзя перевязать кровотечение бинтом, пока внутри сидит осколок!
        if (item.curesInjury == InjuryType.Bleeding && HasInjury(InjuryType.Shrapnel))
        {
            failReason = "Сначала вытащите осколок пинцетом!";
            return false;
        }

        // Если предмет лечит конкретную травму — проверяем, есть ли она у нас
        if (item.curesInjury != InjuryType.None && !HasInjury(item.curesInjury))
        {
            failReason = "Нет подходящей травмы";
            return false;
        }

        // Если это простая аптечка на HP — проверяем, не полное ли здоровье
        if (item.curesInjury == InjuryType.None && item.healAmount > 0f && health.CurrentHealth >= health.MaxHealth)
        {
            failReason = "Здоровье уже полное";
            return false;
        }

        return true;
    }

    // Применение лечения (вызовется после успешного прохождения мини-игры в Этапе 3.2!)
    public void ApplyMedicalTreatment(ItemData item)
    {
        if (item.curesInjury != InjuryType.None && activeInjuries.Remove(item.curesInjury))
        {
            Debug.Log($"Травма вылечена: {item.curesInjury}!");
            OnInjuriesChanged?.Invoke();
        }

        if (item.healAmount > 0f)
        {
            health.Heal(item.healAmount);
            Debug.Log($"Восстановлено {item.healAmount} HP!");
        }
    }
}
