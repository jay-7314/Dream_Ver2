using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SystemMenu : MonoBehaviour
{
    [SerializeField] GameObject menuPanel;
    [SerializeField] SlotPanelUI slotPanel;
    [SerializeField] TextMeshProUGUI skipLabel;

    float prevTimeScale = 1f;

    private void Awake()
    {
        menuPanel.SetActive(false);
        slotPanel.gameObject.SetActive(false);
        RefreshSkipLabel();
    }

    public void Open()
    {
        prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        menuPanel.SetActive(true);
        RefreshSkipLabel();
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