using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void Load(string sceneName)
    {
        Time.timeScale = 1f;
        GameSession.ResetRun();
        SceneManager.LoadScene(sceneName);
    }
}