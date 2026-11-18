using UnityEngine;
using UnityEngine.SceneManagement;

public class SystemMenu : MonoBehaviour
{
    [SerializeField] GameObject menuPanel;
    [SerializeField] SlotPanelUI slotPanel;

    float prevTimeScale = 1f;

    private void Awake()
    {
        menuPanel.SetActive(false);
        slotPanel.gameObject.SetActive(false);
    }

    public void Open()
    {
        prevTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        menuPanel.SetActive(true);
    }

    public void Close()
    {
        menuPanel.SetActive(false);
        Time.timeScale = prevTimeScale;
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
