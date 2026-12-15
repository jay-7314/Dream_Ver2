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
    [SerializeField] TMP_Text titleText;
    [SerializeField] TitleCharacter[] characters;

    bool selecting;
    TitleCharacter selected;

    void Awake()
    {
        infoPanel.SetActive(false);
        slotPanel.gameObject.SetActive(false);
    }

    public void OnStartPressed()
    {
        enemies.SetActive(false);
        mainMenu.SetActive(false);
        titleText.gameObject.SetActive(false);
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
        nameText.text = LocTr.Of(data.displayName);
        traitText.text = LocTr.Of(data.trait, "char." + data.name + ".trait");
        storyText.text = LocTr.Of(data.story, "char." + data.name + ".story");
    }

    public void OnConfirmPressed()
    {
        SaveData.StartTemporaryGame(System.Array.IndexOf(characters, selected));
        SceneManager.LoadScene("Village");
    }

    public void OnBackpressed()
    {
        selecting = false;
        selected = null;
        infoPanel.SetActive(false);
        enemies.SetActive(true);
        mainMenu.SetActive(true);
        titleText.gameObject.SetActive(true);

        foreach (var c in characters)
        {
            c.SetRunning(true);
        }
    }

    public void OnLoadPressed()
    {
        slotPanel.Open(true, OnLoadSlot);
    }

    void OnLoadSlot(int slot)
    {
        SaveData.SelectSlot(slot);
        SceneManager.LoadScene("Village");
    }
}