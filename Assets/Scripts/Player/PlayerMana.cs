using UnityEngine;

public class PlayerMana : MonoBehaviour
{
    int maxMp = 50;
    float regenPerSec = 1f;
    float current;

    public int Max => maxMp;
    public int Current => Mathf.FloorToInt(current);

    private void Start()
    {
        CharacterData data = CharacterApplier.Current;
        if(data != null)
        {
            maxMp = data.maxMp;
            regenPerSec = data.mpRegen;
        }
        current = maxMp;
    }

    private void Update()
    {
        if(current < maxMp)
        {
            current = Mathf.Min(maxMp, current + regenPerSec * Time.deltaTime);
        }
    }

    public bool TrySpend(int amount)
    {
        if (current < amount) return false;
        current -= amount;
        return true;
    }

    public void Restore(int amount)
    {
        current = Mathf.Min(maxMp, current + amount);
    }

    [ContextMenu("test Spend 20")]
    void TestSpend()
    {
        Debug.Log($"MP 20사용 {TrySpend(20)}, 남은 MP {current} / {Max}");
    }
}
