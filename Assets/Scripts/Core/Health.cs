using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] float invincibleTime = 0f;

    public UnityEvent onDied;
    public UnityEvent onDamaged;

    int current;
    bool dead;
    float invincibleUntil;
    PlayerEquipStats equip;

    public int Current => current;
    public int Max => maxHealth;
    public bool IsDead => dead;

    private void Awake()
    {
        current = maxHealth;
        equip = GetComponent<PlayerEquipStats>();
    }

    public bool TakeDamage(int amount)
    {
        if (dead) return false;

        if (Time.time < invincibleUntil) return false;
        invincibleUntil = Time.time + invincibleTime;

        if (equip != null) amount = equip.ReduceDamage(amount);

        current -= amount;
        Debug.Log($"{name} 체력 {current} / {maxHealth}");
        onDamaged.Invoke();

        if (current <= 0)
        {
            dead = true;
            onDied.Invoke();
        }
        return true;
    }

    public void ResetHealth()
    {
        current = maxHealth;
        dead = false;
    }

    public void GiveInvincible(float seconds)
    {
        invincibleUntil = Time.time + seconds;
    }

    public bool Heal(int amount)
    {
        if (dead) return false;
        if (current >= maxHealth) return false;

        current = Mathf.Min(maxHealth, current + amount);
        Debug.Log($"{name} 회복 체력 {current}/{maxHealth}");
        return true;
    }


    public void FallPenalty(float ratio)
    {
        if (dead) return;
        int loss = Mathf.CeilToInt(maxHealth * ratio);
        current = Mathf.Max(1, current - loss);
        Debug.Log($"{name} 낙사 체력 {current}/{maxHealth}");
    }

    public void SetMaxHealth(int value)
    {
        maxHealth = value;
        current = maxHealth;
    }

    public void AddMaxHealth(int amount)
    {
        maxHealth += amount;
        current += amount;
    }

}
