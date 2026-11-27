using UnityEngine;

public class BossBarLink : MonoBehaviour
{
    GameObject bar;
    HealthBarUI barUI;

    void Awake()
    {
        GameObject hud = GameObject.Find("HUDCanvas");
        if (hud != null)
        {
            Transform t = hud.transform.Find("BossHPBack");
            if (t != null)
            {
                bar = t.gameObject;
                barUI = t.GetComponent<HealthBarUI>();
            }
        }
    }

    void OnEnable()
    {
        if (bar == null) return;
        bar.SetActive(true);
        if (barUI != null) barUI.Setup(GetComponent<Health>());
    }

    public void Hide()
    {
        if (bar != null) bar.SetActive(false);
    }
}