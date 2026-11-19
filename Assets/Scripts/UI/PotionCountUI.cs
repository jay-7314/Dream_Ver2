using TMPro;
using UnityEngine;

public class PotionCountUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI countText;

    int lastCount = -1;

    void Update()
    {
        string id = Inventory.Bag.GetBelt(0);
        int count = string.IsNullOrEmpty(id) ? 0 : Inventory.CountOf(id);

        if (count == lastCount) return;

        lastCount = count;
        countText.text = $"x  {count}";
    }
}