using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MPBarUI : MonoBehaviour
{
    [SerializeField] PlayerMana mana;
    [SerializeField] Slider slider;
    [SerializeField] TextMeshProUGUI label;

    private void Update()
    {
        if(mana == null) return;

        slider.maxValue = mana.Max;
        slider.value = mana.Current;

        if(label != null)
        {
            label.text = $"{mana.Current} / {mana.Max}";
        }
    }
}
