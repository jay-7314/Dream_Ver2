using TMPro;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TextMeshProUGUI goldText;
    [SerializeField] TextMeshProUGUI potionText;
    [SerializeField] TextMeshProUGUI messageText;
    [SerializeField] PlayerController player;
    [SerializeField] int potionPrice = 300;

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

    public void BuyPotion()
    {
        if (SaveData.SpendGold(potionPrice))
        {
            SaveData.AddPotion(1);
            messageText.text = "체력 물약을 구매했습니다.";
        }
        else
        {
            messageText.text = "골드가 부족합니다.";
        }
        Refresh();
    }

    void Refresh()
    {
        goldText.text = "보유 골드 : " + SaveData.Gold;
        potionText.text = "보유 물약 : " + SaveData.Potion;
    }
}