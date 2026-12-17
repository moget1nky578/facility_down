using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [Header("Настройки здоровья")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int teamId = 2; // 1 = Игроки, 2 = Враги

    private float currentHealth;
    private bool isDead;

    // События для UI, анимаций и ИИ врага
    public Action<float, float> OnHealthChanged; // (текущее HP, макс HP)
    public Action OnDied;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public int TeamId => teamId;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(DamageInfo info)
    {
        if (isDead) return;

        // Вызов наш готового расчёта с учётом команд и режима FF
        float finalDamage = info.CalculateFinalDamage(teamId);

        // Если урон равен 0 (например, FriendlyFireMode.Off по союзнику) — выходим
        if (finalDamage <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth - finalDamage, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log($"{gameObject.name} получил {finalDamage} урона! Осталось HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        isDead = true;
        OnDied?.Invoke();
        Debug.Log($"{gameObject.name} погиб!");
    }
}
