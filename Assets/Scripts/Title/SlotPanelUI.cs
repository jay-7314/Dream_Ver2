using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotPanelUI : MonoBehaviour
{
    [SerializeField] Button[] slotButtons;
    [SerializeField] CharacterData[] characters;
    [SerializeField] TextMeshProUGUI titleText;

    bool loadMode;
    Action<int> onChosen;

    private void Awake()
    {
        for(int i = 0; i<slotButtons.Length; i++)
        {
            int slot = i;
            slotButtons[i].onClick.AddListener(() => OnSlotClicked(slot));
        }
    }

    public void Open(bool load, Action<int> chosen)
    {
        loadMode = load;
        onChosen = chosen;
        if (titleText != null) titleText.text = load ? "불러올 슬롯 선택" : "저장할 슬롯 선택";
        gameObject.SetActive(true);
        ReFresh();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void SetLable(int slot, string text)
    {
        slotButtons[slot].GetComponentInChildren<TextMeshProUGUI>().text = text;
    }

    void ReFresh()
    {
        for(int i = 0; i<slotButtons.Length; i++)
        {
            bool has = SaveData.HasSlot(i);
            TextMeshProUGUI label = slotButtons[i].GetComponentInChildren<TextMeshProUGUI>();

            if (has)
            {
                int c = Mathf.Clamp(SaveData.GetCharacter(i), 0, characters.Length - 1);
                label.text = $"슬롯 {i+1} : {characters[c].displayName} / 클리어 {SaveData.GetClearCount(i)}회 / 골드 {SaveData.GetGold(i)}";
            }
            else
            {
                label.text = $"슬롯 {i+1} : 비어있음";
            }

            slotButtons[i].interactable = !loadMode || has;
        }
    }

    void OnSlotClicked(int slot)
    {
        onChosen?.Invoke(slot);
    }
}
