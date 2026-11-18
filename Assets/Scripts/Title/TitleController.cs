using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleController : MonoBehaviour
{
    [SerializeField] GameObject enemies;
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject infoPanel;
    [SerializeField] SlotPanelUI slotPanel;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text traitText;
    [SerializeField] TMP_Text storyText;
    [SerializeField] TitleCharacter[] characters;

    bool selecting;
    TitleCharacter selected;
    int pendingSlot = -1;

    void Awake()
    {
        infoPanel.SetActive(false);
        slotPanel.gameObject.SetActive(false);
    }

    public void OnStartPressed()
    {
        enemies.SetActive(false);
        mainMenu.SetActive(false);
        infoPanel.SetActive(true);
        selecting = true;
        SelectCharacter(characters[0]);
    }

    public void SelectCharacter(TitleCharacter character)
    {
        if (!selecting) return;

        selected = character;
        foreach (var c in characters)
        {
            c.SetRunning(c == selected);
        }

        CharacterData data = selected.Data;
        nameText.text = data.displayName;
        traitText.text = data.trait;
        storyText.text = data.story;
    }

    public void OnConfirmPressed()
    {
        if (!selecting || selected == null) return;

        pendingSlot = -1;
        slotPanel.Open(false, OnNewGameSlot);
    }

    public void OnBackpressed()
    {
        selecting = false;
        selected = null;
        infoPanel.SetActive(false);
        enemies.SetActive(true);
        mainMenu.SetActive(true);

        foreach(var c in characters)
        {
            c.SetRunning(true);
        }
    }

    void OnNewGameSlot(int slot)
    {
        if (SaveData.HasSlot(slot) && pendingSlot != slot)
        {
            pendingSlot = slot;
            slotPanel.SetLable(slot, "슬롯 " + (slot + 1) + " : 덮어쓰려면 한 번 더 누르세요");
            return;
        }

        int index = System.Array.IndexOf(characters, selected);
        SaveData.StartNewGame(slot, index);
        SceneManager.LoadScene("Village");
    }

    public void OnLoadPressed()
    {
        pendingSlot = -1;
        slotPanel.Open(true, OnLoadSlot);
    }

    void OnLoadSlot(int slot)
    {
        SaveData.SelectSlot(slot);
        SceneManager.LoadScene("Village");
    }
}