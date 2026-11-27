using UnityEngine;

public class StartPlatform : MonoBehaviour
{
    public static StartPlatform Instance;

    SpriteRenderer sr;
    Collider2D col;

    void Awake()
    {
        Instance = this;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        Debug.Log("[StartPlatform] 등록됨: " + name);
    }

    public void SetVisible(bool on)
    {
        Debug.Log("[StartPlatform] SetVisible " + on + " / " + name);
        sr.enabled = on;
        col.enabled = on;
    }
}