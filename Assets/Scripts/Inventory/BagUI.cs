using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BagUI : MonoBehaviour
{
    [SerializeField] BagSlotUI slotPrefab;
    [SerializeField] Transform gridRoot;
    [SerializeField] ItemDatabase database;

    [Header("설명 칸")]
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text descText;
    [SerializeField] TMP_Text priceText;
    [SerializeField] Button equipButton;

    BagSlotUI[] slotUIs;
    int selected = -1;

    public bool IsOpen => gameObject.activeSelf;

    void Awake()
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
        if (slotUIs != null) return;

        slotUIs = new BagSlotUI[Bag.SlotCount];

        for (int i = 0; i < Bag.SlotCount; i++)
        {
            slotUIs[i] = Instantiate(slotPrefab, gridRoot);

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

    public void OnEquipPressed()
    {
        if (selected < 0) return;

        ItemSlot slot = Inventory.Bag.slots[selected];
        if (slot.IsEmpty) return;

        ItemData item = database.Get(slot.itemId);
        if (item == null) return;

        Inventory.Equip(selected, item, CharacterApplier.AllowedWeapon, out string message);

        Refresh();
        descText.text = message;
    }

    void Refresh()
    {
        Bag bag = Inventory.Bag;

        for (int i = 0; i < Bag.SlotCount; i++)
        {
            ItemSlot slot = bag.slots[i];
            ItemData item = slot.IsEmpty ? null : database.Get(slot.itemId);

            slotUIs[i].Show(item, slot.count);
        }

        ShowDetail();
    }

    void ShowDetail()
    {
        equipButton.interactable = false;

        if (selected < 0)
        {
            nameText.text = "아이템을 선택하세요";
            descText.text = "";
            priceText.text = "";
            return;
        }

        ItemSlot slot = Inventory.Bag.slots[selected];

        if (slot.IsEmpty)
        {
            nameText.text = "빈 칸";
            descText.text = "";
            priceText.text = "";
            return;
        }

        ItemData item = database.Get(slot.itemId);

        if (item == null)
        {
            nameText.text = slot.itemId;
            descText.text = "";
            priceText.text = "";
            return;
        }

        equipButton.interactable = item.type == ItemType.Equipment;
        nameText.text = item.displayName;
        descText.text = item.description;
        priceText.text = "가격 " + item.price + "G";
    }
}