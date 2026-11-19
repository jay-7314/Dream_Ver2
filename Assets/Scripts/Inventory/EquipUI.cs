using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipUI : MonoBehaviour
{
    [SerializeField] BagSlotUI[] slotUIs;
    [SerializeField] ItemDatabase database;

    [Header("설명 칸")]
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descText;
    [SerializeField] TextMeshProUGUI priceText;
    [SerializeField] Button unequipButton;

    static readonly string[] SlotNames = { "무기", "헬멧", "갑옷", "바지", "부치", "반지", "목걸이" };

    int selected = -1;
    bool built;

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Open()
    {
        Build();
        selected = -1;
        gameObject.SetActive(true);
        Refresh();
    }
    public void Close()
    {
        gameObject.SetActive(false);
    }

    void Build()
    {
        if (built) return;
        built = true;

        for(int i =0; i<slotUIs.Length; i++)
        {
            int index = i;
            Button button = slotUIs[i].gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => Select(index));
        }
    }

    void Select(int index)
    {
        selected = index;
        ShowDetail();
    }

    public void OnUnequipPressed()
    {
        if (selected < 0) return;
        bool ok = Inventory.Unequip((EquipSlot)selected, out string message);

        Refresh();
        descText.text = message;
    }

    public void Refresh()
    {
        Bag bag = Inventory.Bag;

        for(int i =0; i<slotUIs.Length && i<Bag.EquipCount; i++)
        {
            ItemSlot slot = bag.equipped[i];
            ItemData item = slot.IsEmpty ? null : database.Get(slot.itemId);

            slotUIs[i].Show(item, slot.count);
        }
        ShowDetail();
    }

    void ShowDetail()
    {
        unequipButton.interactable = false;

        if(selected < 0)
        {
            nameText.text = "장비칸을 선택하세요";
            descText.text = "";
            priceText.text = "";
            return;
        }

        ItemSlot slot = Inventory.Bag.equipped[selected];

        if (slot.IsEmpty)
        {
            nameText.text = $"{SlotName(selected)}(비어있음)";
            descText.text = "";
            priceText.text = "";
            return;
        }

        ItemData item = database.Get(slot.itemId);

        if(item == null)
        {
            nameText.text = slot.itemId;
            descText.text = "";
            priceText.text = "";
            return;
        }

        unequipButton.interactable = true;
        nameText.text = item.displayName;
        descText.text = item.description;
        priceText.text = $"가격 {item.price}G";
    }


    static string SlotName(int index)
    {
        if (index >= 0 && index < SlotNames.Length) return SlotNames[index];
        return ((EquipSlot)index).ToString();
    }


}
