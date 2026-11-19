using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BagSlotUI : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text countText;

    public void Show(ItemData item, int count, bool alwaysShowCount = false)
    {
        if (item == null || (count <= 0 && !alwaysShowCount))
        {
            icon.enabled = false;
            countText.text = "";
            return;
        }

        icon.enabled = true;
        icon.sprite = item.icon;
        icon.color = count > 0 ? Color.white : new Color(1f, 1f, 1f, 0.35f);
        countText.text = (alwaysShowCount || count > 1) ? count.ToString() : "";
    }
}