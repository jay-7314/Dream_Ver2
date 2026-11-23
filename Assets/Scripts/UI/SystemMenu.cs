using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SystemMenu : MonoBehaviour
{
    [SerializeField] GameObject menuPanel;
    [SerializeField] SlotPanelUI slotPanel;
    [SerializeField] TextMeshProUGUI skipLabel;
    [SerializeField] GameObject unSavedText;
    [SerializeField] BagUI bagUI;

    float prevTimeScale = 1f;

    private void Awake()
    {
        menuPanel.SetActive(false);
        slotPanel.gameObject.SetActive(false);
        RefreshSkipLabel();
        RefreshUnSaved();
    }

    public void Open()
    {
        if (bagUI != null && bagUI.IsOpen) return;

        prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        menuPanel.SetActive(true);
        RefreshSkipLabel();
        RefreshUnSaved();
    }

    public void Close()
    {
        menuPanel.SetActive(false);
        Time.timeScale = prevTimeScale;
    }

    public void OnSkipTogglePressed()
    {
        GameSettings.SkipStage1Talk = !GameSettings.SkipStage1Talk;
        RefreshSkipLabel();
    }

    void RefreshSkipLabel()
    {
        if (skipLabel == null) return;
        skipLabel.text = "Stage 1 설명 : " + (GameSettings.SkipStage1Talk ? "끔" : "켬");
    }

    void RefreshUnSaved()
    {
        if (unSavedText == null) return;
        unSavedText.SetActive(SaveData.IsTemporary);
    }

    public void OnSavePressed()
    {
        if (!SaveData.IsTemporary) return;
        slotPanel.Open(false, OnSaveSlot);
    }

    void OnSaveSlot(int slot)
    {
        SaveData.SaveTemporaryToSlot(slot);
        slotPanel.Close();
        RefreshUnSaved();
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
        Time.timeScale = 1f;
        GameSession.ResetRun();
        SceneManager.LoadScene("Title");
    }
}