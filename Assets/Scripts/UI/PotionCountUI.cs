using TMPro;
using UnityEngine;

public class PotionCountUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI countText;

    int lastCount = -1;

    private void Update()
    {
        int count = SaveData.Potion;
        if (count == lastCount) return;

        lastCount = count;
        countText.text = $"x  {count}";
    }
}
