using UnityEngine;
using UnityEngine.UI;

public class StageMapLines : MonoBehaviour
{
    [SerializeField] RectTransform[] points;
    [SerializeField] float thickness = 8f;
    [SerializeField] Color color = new Color(0.44f, 0.52f, 1f, 0.55f);

    private void Start()
    {
        for(int i =0; i<points.Length-1; i++)
        {
            CreateLine(i, points[i], points[i + 1]);
        }
    }

    void CreateLine(int index, RectTransform a, RectTransform b)
    {
        GameObject go = new GameObject($"Line_{index + 1}_{index + 2}", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);

        Vector2 pa = a.anchoredPosition;
        Vector2 pb = b.anchoredPosition;
        Vector2 diff = pa - pb;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = (pa + pb) * 0.5f;
        rt.sizeDelta = new Vector2(diff.magnitude, thickness);
        rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

    }
}
