using TMPro;
using UnityEngine;

// 이 글자를 키에 맞는 언어로 바꿔 주는 컴포넌트
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public string key;

    TMP_Text label;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        Loc.OnChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        Loc.OnChanged -= Refresh;
    }

    public void Refresh()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        if (string.IsNullOrEmpty(key)) return;

        label.text = Loc.Get(key);
    }
}