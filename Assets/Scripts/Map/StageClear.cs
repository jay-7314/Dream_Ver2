using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageClear : MonoBehaviour
{
    [SerializeField] float delay = 2f;
    [SerializeField] DialogueUI clearDialogue;
    [SerializeField] AudioClip clearSound;
    [SerializeField] GameObject doubleButton;

    [Header("클리어 화면")]
    [SerializeField] PlayerController player;
    [SerializeField] GameObject clearCanvas;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI goldText;
    [SerializeField] TextMeshProUGUI deathText;

    [Header("점수")]
    [SerializeField] int stageNumber = 1;
    [SerializeField] int clearScore = 1;
    [SerializeField] int maxScoreClearsPerDay = 3;
    [SerializeField] bool ignoreDailyLimit;

    [SerializeField] string clearDialogueId = "stage1_clear";

    public bool IsClearing { get; private set; }
    bool done;
    int lastGold;
    bool doubled;

    public void OnBossDied()
    {
        if (done || IsClearing) return;
        IsClearing = true;
        StartCoroutine(ClearRoutine());
    }

    IEnumerator ClearRoutine()
    {
        yield return CoroutineData.GetWaitForSeconds(delay);

        if (clearDialogue != null)
        {
            if (!clearDialogue.PlayById(clearDialogueId)) clearDialogue.Play();
        }
        else
        {
            ShowResult();
        }
    }

    public void ShowResult()
    {
        if (done) return;
        done = true;

        int todayCount = SaveData.GetTodayClearCount(stageNumber);
        bool scoreGiven = ignoreDailyLimit || todayCount < maxScoreClearsPerDay;
        int score = scoreGiven ? clearScore : 0;

        int gold = GameSession.CalcClearGold(stageNumber);
        SaveData.AddClearResult(gold, score);
        SaveData.AddTodayClearCount(stageNumber);
        lastGold = gold;
        Debug.Log($"저장됨 : 클리어 {SaveData.ClearCount}회, 골드 {SaveData.Gold}, 누적 점수 {SaveData.TotalScore}, 오늘 {todayCount + 1}번째");

        string total = " " + Loc.Format("clear.total", SaveData.TotalScore);
        scoreText.text = scoreGiven
            ? Loc.Format("clear.score", score) + total
            : Loc.Get("clear.score_limit") + total;
        goldText.text = Loc.Format("clear.gold", gold);
        deathText.text = Loc.Format("clear.deaths", GameSession.deathCount);
        SoundManager.Play(clearSound);
        clearCanvas.SetActive(true);
        if (doubleButton != null) doubleButton.SetActive(AdManager.IsReady());
        if (player != null) player.SetInputLocked(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        GameSession.ResetRun();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void WatchAd()
    {
        if (doubled) return;
        AdManager.Show(GiveBonus);
    }

    void GiveBonus()
    {
        if (doubled) return;
        doubled = true;

        SaveData.AddGold(lastGold);
        goldText.text = Loc.Format("clear.gold_double", lastGold * 2);
        doubleButton.SetActive(false);

        Debug.Log($"보너스 골드 {lastGold}저장. 총 골드 {SaveData.Gold}");
    }
}