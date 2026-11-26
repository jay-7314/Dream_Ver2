using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] Health target;
    [SerializeField] Image fill;
    [SerializeField] Image trail;
    [SerializeField] TMP_Text label;
    [SerializeField] float trailDelay = 0.4f;
    [SerializeField] float trailSpeed = 0.5f;

    [SerializeField] bool changeColorWhenLow = false;
    [SerializeField] Color highColor = new Color(0.3f, 0.8f, 0.3f);
    [SerializeField] Color midColor = new Color(1f, 0.85f, 0.2f);
    [SerializeField] Color lowColor = new Color(0.85f, 0.2f, 0.2f);
    [SerializeField] float highThreshold = 0.7f;
    [SerializeField] float lowThreshold = 0.3f;

    float lastRatio = 1f;
    float delayTimer;

    public void Setup(Health h)
    {
        target = h;
    }

    void Update()
    {
        if (target == null) return;

        int cur = Mathf.Max(0, target.Current);
        float ratio = (float)cur / target.Max;
        fill.fillAmount = ratio;

        if (changeColorWhenLow)
        {
            if (ratio > highThreshold) fill.color = highColor;
            else if (ratio > lowThreshold) fill.color = midColor;
            else fill.color = lowColor;
        }

        if (trail != null)
        {
            if (ratio < lastRatio) delayTimer = trailDelay;
            delayTimer -= Time.deltaTime;

            if (trail.fillAmount < ratio) trail.fillAmount = ratio;
            else if (delayTimer <= 0f)
                trail.fillAmount = Mathf.MoveTowards(trail.fillAmount, ratio, trailSpeed * Time.deltaTime);
        }
        lastRatio = ratio;

        if (label != null) label.text = $"{cur} / {target.Max}";
    }
}