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
        if (titleText != null) titleText.text = Loc.Get(load ? "saveslot.title_load" : "saveslot.title_save");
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
                label.text = Loc.Format("saveslot.line", i + 1, LocTr.Of(characters[c].displayName), SaveData.GetClearCount(i), SaveData.GetGold(i));
            }
            else
            {
                label.text = Loc.Format("saveslot.empty", i + 1);
            }

            slotButtons[i].interactable = !loadMode || has;
        }
    }

    void OnSlotClicked(int slot)
    {
        onChosen?.Invoke(slot);
    }
}
