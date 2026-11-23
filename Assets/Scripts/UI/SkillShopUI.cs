using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillShopUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] GameObject shopPanel;
    [SerializeField] ShopUI shopUI;
    [SerializeField] SkillData[] skills;
    [SerializeField] Button[] skillButtons;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descText;
    [SerializeField] TextMeshProUGUI priceText;
    [SerializeField] TextMeshProUGUI messageText;

    int selected = -1;

    void Awake()
    {
        panel.SetActive(false);
        for (int i = 0; i < skillButtons.Length; i++)
        {
            int index = i;
            skillButtons[i].onClick.AddListener(() => Select(index));
        }
    }

    public void Open()
    {
        shopPanel.SetActive(false);
        panel.SetActive(true);
        messageText.text = "";
        selected = -1;
        Refresh();
        ShowDetail(null);
    }

    public void Close()
    {
        panel.SetActive(false);
        shopPanel.SetActive(true);
        shopUI.Refresh();
    }

    void Refresh()
    {
        scoreText.text = $"사용 가능한 점수 : {SaveData.AvailableScore}";

        for (int i = 0; i < skillButtons.Length; i++)
        {
            if (i >= skills.Length || skills[i] == null)
            {
                skillButtons[i].gameObject.SetActive(false);
                continue;
            }

            skillButtons[i].gameObject.SetActive(true);
            TextMeshProUGUI label = skillButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            bool owned = SaveData.HasSkill(skills[i].skillId);
            label.text = owned ? $"{skills[i].displayName} (보유)" : skills[i].displayName;
        }
    }

    void Select(int index)
    {
        if (index >= skills.Length) return;
        selected = index;
        ShowDetail(skills[index]);
    }

    void ShowDetail(SkillData skill)
    {
        if (skill == null)
        {
            nameText.text = "스킬을 선택하세요.";
            descText.text = "";
            priceText.text = "";
            return;
        }

        nameText.text = skill.displayName;
        descText.text = $"{skill.description}\nMP {skill.mpCost} / 쿨타임 {skill.cooldown}초";
        priceText.text = SaveData.HasSkill(skill.skillId) ? "보유 중" : $"가격 {skill.scorePrice}점";
    }

    public void OnBuyPressed()
    {
        if (selected < 0 || skills[selected] == null)
        {
            messageText.text = "구매할 스킬을 선택하세요.";
            return;
        }

        SkillData skill = skills[selected];
        if (SaveData.HasSkill(skill.skillId))
        {
            messageText.text = "이미 가지고 있는 스킬입니다.";
        }
        else if (SaveData.BuySkill(skill.skillId, skill.scorePrice))
        {
            messageText.text = $"{skill.displayName}을(를) 구매했습니다.";
        }
        else
        {
            messageText.text = "점수가 부족합니다.";
        }

        Refresh();
        ShowDetail(skill);
    }
}