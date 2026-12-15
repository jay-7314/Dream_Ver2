using UnityEngine;

public class HowToMenu : MonoBehaviour
{
    public GameObject panel;
    public GameObject button;

    void Awake()
    {
        // 휴대폰에서는 조작법 버튼을 숨긴다
        if (button != null)
        {
            button.SetActive(!Application.isMobilePlatform);
        }
    }

    public void Open()
    {
        panel.SetActive(true);
    }

    public void Close()
    {
        panel.SetActive(false);
    }
}