using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipShopUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] ItemDatabase database;
    [SerializeField] Transform tabRoot;
    [SerializeField] Transform gridRoot;
    [SerializeField] TextMeshProUGUI goldText;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descText;
    [SerializeField] TextMeshProUGUI priceText;
    [SerializeField] TextMeshProUGUI messageText;
    [SerializeField] PlayerController player;

    const int GradeCount = 7;
    static readonly string[] prefixes = { "", "helmet_", "armor_", "pants_", "boots_", "ring_", "necklace_" };

    BagSlotUI[] slotUIs;
    ItemData[] current = new ItemData[GradeCount];
    int selected = -1;

    private void Awake()
    {
        panel.SetActive(false);
        Button[] tabs = tabRoot.GetComponentsInChildren<Button>(true);
        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;
            tabs[i].onClick.AddListener(() => ShowTab(index));
        }

        slotUIs = gridRoot.GetComponentsInChildren<BagSlotUI>(true);
        for (int i = 0; i < slotUIs.Length; i++)
        {
            Button b = slotUIs[i].GetComponent<Button>();
            if (b == null)
            {
                b = slotUIs[i].gameObject.AddComponent<Button>();
            }

            int index = i;
            b.onClick.AddListener(() => Select(index));
        }
    }

    public void Open()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        if (player != null) player.SetInputLocked(true);
        messageText.text = "";
        goldText.text = Loc.Format("shop.gold", SaveData.Gold);
        ShowTab(0);
    }

    public void Close()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        if (player != null) player.SetInputLocked(false);
    }

    string GetPrefix(int tab)
    {
        if (tab != 0)
        {
            return prefixes[tab];
        }
        return CharacterApplier.AllowedWeapon == WeaponKind.Axe ? "axe_" : "sword_";
    }

    void ShowTab(int tab)
    {
        string prefix = GetPrefix(tab);
        for (int i = 0; i < slotUIs.Length; i++)
        {
            ItemData item = null;
            if (i < GradeCount)
            {
                item = database.Get(prefix + (i + 1));
                current[i] = item;
            }
            slotUIs[i].Show(item, item != null ? 1 : 0);
        }
        selected = -1;
        ShowDetail(null);
        messageText.text = "";
    }

    void Select(int index)
    {
        if (index >= GradeCount) return;
        selected = index;
        ShowDetail(current[index]);
    }

    void ShowDetail(ItemData item)
    {
        if (item == null)
        {
            nameText.text = Loc.Get("shop.selectitem");
            descText.text = "";
            priceText.text = "";
            return;
        }
        nameText.text = LocTr.Of(item.displayName);
        descText.text = LocTr.Of(item.description);
        priceText.text = Loc.Format("shop.price", item.price);
    }

    public void OnBuyPressed()
    {
        if (selected < 0 || current[selected] == null)
        {
            messageText.text = Loc.Get("shop.selectbuy");
            return;
        }

        ItemData item = current[selected];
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
        goldText.text = Loc.Format("shop.gold", SaveData.Gold);
    }

}