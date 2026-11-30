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
    }

    public void SetVisible(bool on)
    {
        sr.enabled = on;
        col.enabled = on;
    }
}