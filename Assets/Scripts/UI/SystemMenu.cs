using System;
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
    [SerializeField] GameObject confirmPanel;
    [SerializeField] TextMeshProUGUI confirmText;

    float prevTimeScale = 1f;
    Action pendingConfirm;

    private void Awake()
    {
        menuPanel.SetActive(false);
        slotPanel.gameObject.SetActive(false);
        if (confirmPanel != null) confirmPanel.SetActive(false);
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

    // ---------- 확인창 ----------
    void ShowConfirm(string message, Action onYes)
    {
        if (confirmPanel == null)
        {
            onYes?.Invoke();
            return;
        }
        pendingConfirm = onYes;
        if (confirmText != null) confirmText.text = message;
        confirmPanel.SetActive(true);
    }

    public void OnConfirmYes()
    {
        confirmPanel.SetActive(false);
        Action action = pendingConfirm;
        pendingConfirm = null;
        action?.Invoke();
    }

    public void OnConfirmNo()
    {
        confirmPanel.SetActive(false);
        pendingConfirm = null;
    }

    // ---------- 저장 ----------
    public void OnSavePressed()
    {
        if (!SaveData.IsTemporary) return;
        slotPanel.Open(false, OnSaveSlot);
    }

    void OnSaveSlot(int slot)
    {
        if (SaveData.HasSlot(slot))
        {
            ShowConfirm("슬롯 " + (slot + 1) + "에 이미 저장된 데이터가 있습니다.\n덮어쓰시겠습니까?",
                () => DoSave(slot));
            return;
        }
        DoSave(slot);
    }

    void DoSave(int slot)
    {
        SaveData.SaveTemporaryToSlot(slot);
        slotPanel.Close();
        RefreshUnSaved();
    }

    // ---------- 불러오기 ----------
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

    // ---------- 타이틀 ----------
    public void OnTitlePressed()
    {
        if (SaveData.IsTemporary)
        {
            ShowConfirm("저장하지 않은 진행은 사라집니다.\n타이틀로 돌아갈까요?", GoTitle);
            return;
        }
        GoTitle();
    }

    void GoTitle()
    {
        Time.timeScale = 1f;
        GameSession.ResetRun();
        SceneManager.LoadScene("Title");
    }
}