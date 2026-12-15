using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillShopUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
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
        panel.SetActive(true);
        messageText.text = "";
        selected = -1;
        Refresh();
        ShowDetail(null);
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    void Refresh()
    {
        scoreText.text = Loc.Format("skill.score", SaveData.AvailableScore);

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
            label.text = owned ? Loc.Format("skill.owned_name", LocTr.Of(skills[i].displayName)) : LocTr.Of(skills[i].displayName);
        }
    }

    void Select(int index)
    {
        if (index >= skills.Length) return;
        selected = index;
        messageText.text = "";
        ShowDetail(skills[index]);
    }

    void ShowDetail(SkillData skill)
    {
        if (skill == null)
        {
            nameText.text = Loc.Get("skill.select");
            descText.text = "";
            priceText.text = "";
            return;
        }

        nameText.text = LocTr.Of(skill.displayName);
        descText.text = Loc.Format("skill.desc", LocTr.Of(skill.description), skill.mpCost, skill.cooldown);

        if (SaveData.HasSkill(skill.skillId))
            priceText.text = Loc.Get("skill.owned");
        else
            priceText.text = Loc.Format("skill.price_have", skill.scorePrice, SaveData.AvailableScore);
    }

    public void OnBuyPressed()
    {
        if (selected < 0 || skills[selected] == null)
        {
            messageText.text = Loc.Get("skill.selectbuy");
            return;
        }

        SkillData skill = skills[selected];
        if (SaveData.HasSkill(skill.skillId))
        {
            messageText.text = Loc.Get("skill.already");
        }
        else if (SaveData.BuySkill(skill.skillId, skill.scorePrice))
        {
            messageText.text = Loc.Format("shop.bought", LocTr.Of(skill.displayName));
        }
        else
        {
            int lack = skill.scorePrice - SaveData.AvailableScore;
            messageText.text = Loc.Format("skill.nopoints_lack", lack);
        }

        Refresh();
        ShowDetail(skill);
    }
}