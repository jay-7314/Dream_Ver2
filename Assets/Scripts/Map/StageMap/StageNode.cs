using System;
using UnityEngine;
using UnityEngine.UI;

public class StageNode : MonoBehaviour
{
    [SerializeField] string stageTitle = "Stage 1";
    [SerializeField] string sceneName = "Stage1";
    [SerializeField] float selectedScale = 1.25f;

    public string StageTitle => stageTitle;
    public string SceneName => sceneName;
    public bool IsReady => !string.IsNullOrEmpty(sceneName);

    public event Action<StageNode> Clicked;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    public void SetSelected(bool selected)
    {
        transform.localScale = selected ? Vector3.one * selectedScale : Vector3.one;
    }

    void OnClick()
    {
        Clicked?.Invoke(this);
    }
}