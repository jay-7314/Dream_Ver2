using UnityEngine;
using UnityEngine.InputSystem;

public class PotionUser : MonoBehaviour
{
    [SerializeField] ItemDatabase database;
    [SerializeField] float cooldown = 1f;

    Health health;
    float nextUseTime;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.qKey.wasPressedThisFrame || kb.digit1Key.wasPressedThisFrame) Use(0);
        if (kb.digit2Key.wasPressedThisFrame) Use(1);
        if (kb.digit3Key.wasPressedThisFrame) Use(2);
        if (kb.digit4Key.wasPressedThisFrame) Use(3);
    }

    public void Use(int slotIndex)
    {
        if (Time.timeScale == 0f) return;
        if (Time.time < nextUseTime) return;

        string id = Inventory.Bag.GetBelt(slotIndex);
        if (string.IsNullOrEmpty(id)) return;
        if (Inventory.CountOf(id) <= 0) return;

        ItemData item = database.Get(id);
        if (item == null) return;

        int amount = Mathf.Max(1, Mathf.CeilToInt(health.Max * item.healRatio));

        if (health.Heal(amount))
        {
            Inventory.Remove(id, 1);
            nextUseTime = Time.time + cooldown;
            Debug.Log($"{item.displayName} 사용 : 남은 {Inventory.CountOf(id)}개");
        }
    }
}