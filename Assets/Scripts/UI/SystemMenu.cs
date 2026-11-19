using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SystemMenu : MonoBehaviour
{
    [SerializeField] GameObject menuPanel;
    [SerializeField] SlotPanelUI slotPanel;
    [SerializeField] GameObject saveButton;
    [SerializeField] GameObject unsavedText;
    [SerializeField] GameObject confirmPanel;
    [SerializeField] BagUI bagUI;
    [SerializeField] EquipUI equipUI;

    float prevTimeScale = 1f;
    int pendingSlot = -1;

    private void Awake()
    {
        menuPanel.SetActive(false);
        slotPanel.gameObject.SetActive(false);
        confirmPanel.SetActive(false);
    }

    public void Open()
    {
        if (bagUI.IsOpen || equipUI.IsOpen) return;
        prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        RefreshSaveState();
        menuPanel.SetActive(true);
    }

    public void Close()
    {
        menuPanel.SetActive(false);
        Time.timeScale = prevTimeScale;
    }

    void RefreshSaveState()
    {
        bool temp = SaveData.IsTemporary;
        saveButton.SetActive(temp);
        unsavedText.SetActive(temp);
    }

    public void OnSavePressed()
    {
        pendingSlot = -1;
        slotPanel.Open(false, OnSaveSlot);
    }

    void OnSaveSlot(int slot)
    {
        if (SaveData.HasSlot(slot) && pendingSlot != slot)
        {
            pendingSlot = slot;
            slotPanel.SetLable(slot, "덮어쓰려면 한 번 더 누르세요");
            return;
        }

        SaveData.SaveTemporaryToSlot(slot);
        slotPanel.Close();
        saveButton.SetActive(false);
        StartCoroutine(ShowSavedRoutine());
    }

    IEnumerator ShowSavedRoutine()
    {
        TMP_Text label = unsavedText.GetComponent<TMP_Text>();
        string original = label.text;

        label.text = "저장되었습니다";
        unsavedText.SetActive(true);
        yield return new WaitForSecondsRealtime(1.5f);

        unsavedText.SetActive(false);
        label.text = original;
    }

    public void OnLoadPressed()
    {
        slotPanel.Open(true, OnLoadSlot);
    }

    void OnLoadSlot(int slot)
    {
        SaveData.SelectSlot(slot);
        Time.timeScale = 1f;
        GameSession.ResetRun();
        SceneManager.LoadScene("Village");
    }

    public void OnTitlePressed()
    {
        if (SaveData.IsTemporary)
        {
            confirmPanel.SetActive(true);
            return;
        }
        GoTitle();
    }

    public void OnTitleConfirmed()
    {
        GoTitle();
    }

    public void OnTitleCanceled()
    {
        confirmPanel.SetActive(false);
    }

    void GoTitle()
    {
        Time.timeScale = 1f;
        GameSession.ResetRun();
        SceneManager.LoadScene("Title");
    }

    public void OnBagPressed()
    {
        menuPanel.SetActive(false);
        bagUI.Open();
    }

    public void OnBagClosed()
    {
        bagUI.Close();
        menuPanel.SetActive(true);
    }

    public void OnEquipPressed()
    {
        menuPanel.SetActive(false);
        equipUI.Open();
    }

    public void OnEquipClosed()
    {
        equipUI.Close();
        menuPanel.SetActive(true);
    }
}