using UnityEngine;
using UnityEngine.InputSystem;

public class PotionUser : MonoBehaviour
{
    [SerializeField] int healAmout = 2;

    Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        var kb = Keyboard.current;
        if (kb != null && kb.qKey.wasPressedThisFrame) Use();
    }

    public void Use()
    {
        if (Time.timeScale == 0f) return;
        if (SaveData.Potion <= 0) return;

        if (health.Heal(healAmout))
        {
            SaveData.UsePotion();
            Debug.Log($"물약 사용 : 남은 물약{SaveData.Potion}");
        }
    }
}
