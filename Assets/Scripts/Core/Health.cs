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

    public int Current => current;
    public int Max => maxHealth;
    public bool IsDead => dead;

    private void Awake()
    {
        current = maxHealth;
    }

    public bool TakeDamage(int amount)
    {
        if (dead) return false;

        if (Time.time < invincibleUntil) return false;
        invincibleUntil = Time.time + invincibleTime;

        current -= amount;
        Debug.Log($"{name} 체력 {current} / {maxHealth}");
        onDamaged.Invoke();

        if(current <= 0)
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
}
