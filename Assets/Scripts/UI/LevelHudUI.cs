using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelHudUI : MonoBehaviour
{
    [SerializeField] Slider expBar;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] TextMeshProUGUI levelUpText;
    [SerializeField] float popupTime = 2f;

    int lastLevel;
    Coroutine popupRoutine;

    void Start()
    {
        lastLevel = SaveData.Level;
        if (levelUpText != null) levelUpText.gameObject.SetActive(false);
    }

    void Update()
    {
        int level = SaveData.Level;

        if (level > lastLevel)
        {
            ShowLevelUp(level);
        }
        lastLevel = level;

        if (level >= SaveData.MaxLevel)
        {
            expBar.maxValue = 1;
            expBar.value = 1;
            levelText.text = "Lv " + level + " (MAX)";
            return;
        }

        expBar.maxValue = SaveData.ExpToNext(level);
        expBar.value = SaveData.Exp;
        levelText.text = "Lv " + level;
    }

    void ShowLevelUp(int level)
    {
        if (levelUpText == null) return;
        if (popupRoutine != null) StopCoroutine(popupRoutine);
        popupRoutine = StartCoroutine(PopupRoutine(level));
    }

    IEnumerator PopupRoutine(int level)
    {
        levelUpText.text = "레벨 업!  Lv " + level + "\n스탯 포인트 " + SaveData.StatPoints;
        levelUpText.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(popupTime);
        levelUpText.gameObject.SetActive(false);
        popupRoutine = null;
    }
}