using UnityEditor.Experimental;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    public UnityEvent onDied;

    int current;
    bool dead;

    private void Awake()
    {
        current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;

        current -= amount;
        Debug.Log($"{name} 체력 {current} / {maxHealth}");
        if(current <= 0)
        {
            dead = true;
            onDied.Invoke();
        }
    }
}
