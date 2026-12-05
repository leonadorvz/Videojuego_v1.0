using System;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;
    [SerializeField] UnityEvent onDeath;

    public int Current { get; private set; }
    public int Maximum => maxHealth;
    public bool IsDead => Current <= 0;

    public event Action<int> OnDamaged;
    public event Action<int> OnHealed;

    void Awake()
    {
        Current = Mathf.Max(1, maxHealth);
    }

    public void SetMaxHealth(int newMax)
    {
        maxHealth = Mathf.Max(1, newMax);
        Current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;
        Current = Mathf.Max(0, Current - amount);
        OnDamaged?.Invoke(amount);
        if (Current == 0) onDeath?.Invoke();
    }

    public void Heal(int amount)
    {
        if (!IsDead && amount > 0)
        {
            Current = Mathf.Min(Maximum, Current + amount);
            OnHealed?.Invoke(amount);
        }
    }
}
