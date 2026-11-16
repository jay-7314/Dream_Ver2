using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageClear : MonoBehaviour
{
    [SerializeField] float delay = 2f;
    [SerializeField] DialogueUI clearDialogue;

    [Header("Å¬¸®¾î È­¸é")]
    [SerializeField] PlayerController player;
    [SerializeField] GameObject clearCanvas;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI goldText;
    [SerializeField] TextMeshProUGUI deathText;
    [SerializeField] int clearScore = 1000;

    bool done;

    public void OnBossDied()
    {
        if (done) return;
        StartCoroutine(ClearRoutine());
    }

    IEnumerator ClearRoutine()
    {
        yield return CoroutineData.GetWaitForSeconds(delay);
        if (clearDialogue != null) clearDialogue.Play();
        else ShowResult();
    }

    public void ShowResult()
    {
        if (done) return;
        done = true;
        int gold = GameSession.CalcClearGold();
        SaveData.AddClearResult(gold, clearScore);
        Debug.Log($"ÀúÀåµÊ : Å¬¸®¾î {SaveData.ClearCount}È¸, °ñµå {SaveData.Gold}, ´©Àû Á¡¼ö {SaveData.TotalScore}");

        scoreText.text = "Å¬¸®¾î Á¡¼ö : " + clearScore;
        goldText.text = "È¹µæ °ñµå : " + gold;
        deathText.text = "Á×Àº È½¼ö : " + GameSession.deathCount;
        clearCanvas.SetActive(true);
        if (player != null) player.SetInputLocked(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        GameSession.ResetRun();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}