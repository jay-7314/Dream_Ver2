using TMPro;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TextMeshProUGUI goldText;
    [SerializeField] TextMeshProUGUI potionText;
    [SerializeField] TextMeshProUGUI messageText;
    [SerializeField] PlayerController player;
    [SerializeField] ItemData[] potionItems;
    [SerializeField] TextMeshProUGUI[] buyButtonLabels;

    void Awake()
    {
        panel.SetActive(false);

        for (int i = 0; i < potionItems.Length && i < buyButtonLabels.Length; i++)
        {
            buyButtonLabels[i].text = potionItems[i].displayName + "  " + potionItems[i].price + "G";
        }
    }

    public void Open()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        if (player != null) player.SetInputLocked(true);
        messageText.text = "";
        Refresh();
    }

    public void Close()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        if (player != null) player.SetInputLocked(false);
    }

    public void BuyPotion(int index)
    {
        ItemData item = potionItems[index];

        if (!Inventory.CanAdd(item, 1))
        {
            messageText.text = "가방이 가득 찼습니다.";
            return;
        }

        if (SaveData.SpendGold(item.price))
        {
            Inventory.Add(item, 1);
            messageText.text = item.displayName + "을(를) 구매했습니다.";
        }
        else
        {
            messageText.text = "골드가 부족합니다.";
        }

        Refresh();
    }

    public void Refresh()
    {
        goldText.text = "보유 골드 : " + SaveData.Gold;

        int total = 0;
        foreach (ItemData item in potionItems)
            total += Inventory.Bag.CountOf(item.itemId);

        potionText.text = "보유 물약 : " + total;
    }
}