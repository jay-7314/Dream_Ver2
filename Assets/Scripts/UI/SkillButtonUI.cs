using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillButtonUI : MonoBehaviour
{
    [SerializeField] SkillCaster caster;
    [SerializeField] int slotIndex;
    [SerializeField] SkillData[] skills;
    [SerializeField] Image cooldownFill;
    [SerializeField] TextMeshProUGUI cooldownText;
    [SerializeField] TextMeshProUGUI nameText;

    Button button;
    CanvasGroup group;
    string equippedId = null;
    SkillData skill;

    void Awake()
    {
        button = GetComponent<Button>();
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
    }

    void Update()
    {
        if (caster == null) return;

        string id = SaveData.GetEquippedSkill(slotIndex);
        if (id != equippedId)
        {
            equippedId = id;
            skill = FindSkill(id);
            ShowName();
        }

        if (skill == null)
        {
            if (cooldownFill != null) cooldownFill.fillAmount = 0f;
            if (cooldownText != null) cooldownText.text = "";
            return;
        }

        float remaining = caster.Remaining(skill);

        if (cooldownFill != null)
        {
            cooldownFill.fillAmount = skill.cooldown > 0f ? remaining / skill.cooldown : 0f;
        }

        if (cooldownText != null)
        {
            cooldownText.text = remaining > 0f ? Mathf.CeilToInt(remaining).ToString() : "";
        }
    }

    void ShowName()
    {
        if (nameText != null) nameText.text = skill != null ? skill.displayName : "-";
        if (button != null) button.interactable = skill != null;

        bool has = skill != null;
        group.alpha = has ? 1f : 0f;
        group.blocksRaycasts = has;
    }

    SkillData FindSkill(string skillId)
    {
        if (string.IsNullOrEmpty(skillId)) return null;

        for (int i = 0; i < skills.Length; i++)
        {
            if (skills[i] != null && skills[i].skillId == skillId) return skills[i];
        }
        return null;
    }

    public void OnClick()
    {
        if (skill == null) return;
        caster.Use(skill);
    }
}