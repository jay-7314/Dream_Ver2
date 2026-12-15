using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillEquipUI : MonoBehaviour
{
    [SerializeField] SkillData[] skills;
    [SerializeField] Button[] slotButtons;

    void Awake()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i;
            slotButtons[i].onClick.AddListener(() => CycleSlot(slot));
        }
    }

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            TextMeshProUGUI label = slotButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            SkillData equipped = FindSkill(SaveData.GetEquippedSkill(i));
            label.text = equipped != null ? LocTr.Of(equipped.displayName) : Loc.Get("skill.empty");
        }
    }

    void CycleSlot(int slot)
    {
        int start = IndexOf(SaveData.GetEquippedSkill(slot));

        for (int i = start + 1; i < skills.Length; i++)
        {
            if (skills[i] != null && SaveData.HasSkill(skills[i].skillId))
            {
                SaveData.EquipSkill(slot, skills[i].skillId);
                Refresh();
                return;
            }
        }

        SaveData.UnequipSkill(slot);
        Refresh();
    }

    int IndexOf(string skillId)
    {
        for (int i = 0; i < skills.Length; i++)
        {
            if (skills[i] != null && skills[i].skillId == skillId) return i;
        }
        return -1;
    }

    SkillData FindSkill(string skillId)
    {
        int index = IndexOf(skillId);
        return index >= 0 ? skills[index] : null;
    }
}