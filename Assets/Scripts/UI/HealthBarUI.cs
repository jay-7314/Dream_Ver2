using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] Health target;
    [SerializeField] Image fill;
    [SerializeField] TextMeshProUGUI label;

    private void Update()
    {
        fill.fillAmount = (float)target.Current / target.Max;
        if(label != null)
        {
            label.text = $"{Mathf.Max(0, target.Current)} / {target.Max}";
        }
    }

    public void Setup(Health h)
    {
        target = h;
    }
}
