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

    static readonly string[] SlotKeys = { "slot.weapon", "slot.helmet", "slot.armor", "slot.pants", "slot.boots", "slot.ring", "slot.necklace" };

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
            nameText.text = Loc.Get("equip.select");
            descText.text = "";
            priceText.text = "";
            return;
        }

        ItemSlot slot = Inventory.Bag.equipped[selected];

        if (slot.IsEmpty)
        {
            nameText.text = Loc.Format("equip.empty", SlotName(selected));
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
        nameText.text = LocTr.Of(item.displayName);
        descText.text = LocTr.Of(item.description);
        priceText.text = Loc.Format("shop.price", item.price);
    }


    static string SlotName(int index)
    {
        if (index >= 0 && index < SlotKeys.Length) return Loc.Get(SlotKeys[index]);
        return ((EquipSlot)index).ToString();
    }


}
