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

    static readonly string[] PotionNameKeys = { "shop.potion_small", "shop.potion_medium", "shop.potion_large" };

    void Awake()
    {
        panel.SetActive(false);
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
            messageText.text = Loc.Get("shop.bagfull");
            return;
        }

        if (SaveData.SpendGold(item.price))
        {
            Inventory.Add(item, 1);
            messageText.text = Loc.Format("shop.bought", LocTr.Of(item.displayName));
        }
        else
        {
            messageText.text = Loc.Get("shop.nogold");
        }

        Refresh();
    }

    public void Refresh()
    {
        goldText.text = Loc.Format("shop.gold", SaveData.Gold);

        int total = 0;
        foreach (ItemData item in potionItems)
            total += Inventory.Bag.CountOf(item.itemId);

        potionText.text = Loc.Format("shop.potions", total);

        UpdateButtonLabels();
    }

    void UpdateButtonLabels()
    {
        for (int i = 0; i < potionItems.Length && i < buyButtonLabels.Length; i++)
        {
            string label = i < PotionNameKeys.Length ? Loc.Get(PotionNameKeys[i]) : potionItems[i].displayName;
            buyButtonLabels[i].text = label + "  " + potionItems[i].price + "G";
        }
    }
}