using UnityEngine;

public class AspectLetterbox : MonoBehaviour
{
    const float TargetAspect = 2400f / 1080f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        // 휴대폰은 건드리지 않는다
        if (Application.isMobilePlatform) return;

        GameObject go = new GameObject("AspectLetterbox");
        DontDestroyOnLoad(go);
        go.AddComponent<AspectLetterbox>();

        // 검은 띠를 그리는 배경 카메라
        GameObject back = new GameObject("LetterboxBackground");
        back.transform.SetParent(go.transform);
        Camera backCamera = back.AddComponent<Camera>();
        backCamera.clearFlags = CameraClearFlags.SolidColor;
        backCamera.backgroundColor = Color.black;
        backCamera.cullingMask = 0;
        backCamera.depth = -100f;
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float window = (float)Screen.width / Screen.height;
        float scale = window / TargetAspect;

        Rect rect = new Rect(0f, 0f, 1f, 1f);
        if (scale < 1f)
        {
            rect.height = scale;
            rect.y = (1f - scale) / 2f;
        }
        else if (scale > 1f)
        {
            rect.width = 1f / scale;
            rect.x = (1f - rect.width) / 2f;
        }

        cam.rect = rect;
    }
}