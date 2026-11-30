using UnityEngine;
using UnityEngine.SceneManagement;

public class CastleFail : MonoBehaviour
{
    [SerializeField] GameObject failCanvas;

    bool failed;

    public void OnCastleDestroyed()
    {
        if (failed) return;

        StageClear clear = FindFirstObjectByType<StageClear>();
        if (clear != null && clear.IsClearing) return;

        failed = true;

        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) pc.SetInputLocked(true);

        failCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}