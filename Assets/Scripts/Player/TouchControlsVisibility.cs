using UnityEngine;

public class TouchControlsVisibility : MonoBehaviour
{
    [SerializeField] GameObject controls;
    [SerializeField] bool showInEditor;

    private void Awake()
    {
        controls.SetActive(Application.isMobilePlatform || showInEditor);
    }
}
