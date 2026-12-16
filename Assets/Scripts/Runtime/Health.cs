using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;
    int currentHealth;

    public event Action Died;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public event Action HealthChanged;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if(damage<= 0) return;
        if(currentHealth <= 0) return;
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        HealthChanged?.Invoke();

        Debug.Log($"{gameObject.name} took {damage} damage. Current health: {currentHealth}");

        if(currentHealth == 0)
        {
            Die();
        }

    }

    [ContextMenu("피해 20 주기")]
    void TestDamage() => TakeDamage(20);

    void Die()
    {
        Debug.Log($"{gameObject.name} died.");
        Died?.Invoke();
    }
}
