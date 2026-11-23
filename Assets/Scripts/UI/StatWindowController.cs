using UnityEngine;

public class StatWindowController : MonoBehaviour
{
    [SerializeField] GameObject window;

    void OnEnable()
    {
        SaveData.LeveledUp += Open;
    }

    void OnDisable()
    {
        SaveData.LeveledUp -= Open;
        if (window != null && window.activeSelf) Time.timeScale = 1f;
    }

    public void Open()
    {
        if (window.activeSelf) return;
        if (Time.timeScale == 0f) return;

        window.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Close()
    {
        window.SetActive(false);
        Time.timeScale = 1f;
    }
}