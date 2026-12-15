using UnityEngine;

// Title 화면의 언어 선택 패널을 열고 닫고, 언어를 바꾼다
public class LanguageMenu : MonoBehaviour
{
    public GameObject panel;

    public void Open()
    {
        panel.SetActive(true);
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    public void SetKorean()
    {
        Loc.SetLanguage(0);
        Close();
    }

    public void SetEnglish()
    {
        Loc.SetLanguage(1);
        Close();
    }
}