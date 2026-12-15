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
    [SerializeField] EquipUI equipUI;
    [SerializeField] GameObject confirmPanel;
    [SerializeField] TextMeshProUGUI confirmText;
    [SerializeField] TextMeshProUGUI confirmYesText;

    float prevTimeScale = 1f;
    Action pendingConfirm;
    bool hiddenForEquip;

    private void Awake()
    {
        menuPanel.SetActive(false);
        slotPanel.gameObject.SetActive(false);
        if (confirmPanel != null) confirmPanel.SetActive(false);
        RefreshSkipLabel();
        RefreshUnSaved();
    }

    private void Update()
    {
        // 장비창 때문에 메뉴를 숨긴 상태에서 장비창이 닫히면 메뉴를 다시 보여준다
        if (hiddenForEquip && (equipUI == null || !equipUI.IsOpen))
        {
            hiddenForEquip = false;
            menuPanel.SetActive(true);
        }
    }

    public void Open()
    {
        if (menuPanel.activeSelf) return;
        if (bagUI != null && bagUI.IsOpen) return;
        if (equipUI != null && equipUI.IsOpen) return;

        prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        menuPanel.SetActive(true);
        RefreshSkipLabel();
        RefreshUnSaved();
    }

    public void Close()
    {
        hiddenForEquip = false;
        if (equipUI != null && equipUI.IsOpen) equipUI.Close();
        menuPanel.SetActive(false);
        Time.timeScale = prevTimeScale;
    }

    // ---------- 장비 ----------
    public void OnEquipPressed()
    {
        if (equipUI == null) return;

        hiddenForEquip = true;
        menuPanel.SetActive(false);
        equipUI.Open();
    }

    public void OnSkipTogglePressed()
    {
        GameSettings.SkipStage1Talk = !GameSettings.SkipStage1Talk;
        RefreshSkipLabel();
    }

    void RefreshSkipLabel()
    {
        if (skipLabel == null) return;
        skipLabel.text = Loc.Get(GameSettings.SkipStage1Talk ? "menu.talk_skip" : "menu.talk_show");
    }

    void RefreshUnSaved()
    {
        if (unSavedText == null) return;
        unSavedText.SetActive(SaveData.IsTemporary);
    }

    // ---------- 확인창 ----------
    void ShowConfirm(string message, string yesLabel, Action onYes)
    {
        if (confirmPanel == null)
        {
            onYes?.Invoke();
            return;
        }
        pendingConfirm = onYes;
        if (confirmText != null) confirmText.text = message;
        if (confirmYesText != null) confirmYesText.text = yesLabel;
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
        slotPanel.Open(false, OnSaveSlot);
    }

    void OnSaveSlot(int slot)
    {
        if (!SaveData.IsTemporary && slot == SaveData.CurrentSlot)
        {
            ShowConfirm(Loc.Get("menu.autosaved"), Loc.Get("menu.ok"), null);
            return;
        }

        if (SaveData.HasSlot(slot))
        {
            ShowConfirm(Loc.Format("menu.overwrite", slot + 1),
                Loc.Get("menu.overwrite_yes"),
                () => DoSave(slot));
            return;
        }
        DoSave(slot);
    }

    void DoSave(int slot)
    {
        if (SaveData.IsTemporary)
        {
            SaveData.SaveTemporaryToSlot(slot);
        }
        else
        {
            SaveData.SaveCurrentToSlot(slot);
        }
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
            ShowConfirm(Loc.Get("menu.leave_msg"), Loc.Get("menu.leave"), GoTitle);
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