using UnityEngine;
using UnityEngine.UI;

public class BeltUI : MonoBehaviour
{
    [SerializeField] BagSlotUI[] slotUIs;
    [SerializeField] ItemDatabase database;

    PotionUser potionUser;

    void Start()
    {
        potionUser = FindFirstObjectByType<PotionUser>();

        for (int i = 0; i < slotUIs.Length; i++)
        {
            int index = i;
            Button button = slotUIs[i].gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => UseSlot(index));
        }
    }

    void UseSlot(int index)
    {
        if (potionUser != null) potionUser.Use(index);
    }

    void Update()
    {
        Bag bag = Inventory.Bag;

        for (int i = 0; i < slotUIs.Length && i < Bag.BeltCount; i++)
        {
            string id = bag.GetBelt(i);

            if (string.IsNullOrEmpty(id))
            {
                slotUIs[i].Show(null, 0, true);
                continue;
            }

            slotUIs[i].Show(database.Get(id), bag.CountOf(id), true);
        }
    }
}