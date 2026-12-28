using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [Header("Настройки здоровья")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private int teamId = 2; // 1 = Игроки, 2 = Враги

    private float currentHealth;
    private bool isDead;

    public Action<float, float> OnHealthChanged;
    public Action<DamageInfo> OnDamaged;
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

        float finalDamage = info.CalculateFinalDamage(teamId);

        if (finalDamage <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth - finalDamage, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnDamaged?.Invoke(info);

        Debug.Log($"{gameObject.name} получил {finalDamage} урона! Осталось HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void ApplyDirectDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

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
