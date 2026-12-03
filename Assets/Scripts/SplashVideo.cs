using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class SplashVideo : MonoBehaviour
{
    [SerializeField] VideoPlayer video;
    [SerializeField] string nextScene = "Title";
    [SerializeField] float maxWait = 8f;

    IEnumerator Start()
    {
        video.playOnAwake = false;
        video.isLooping = false;
        video.skipOnDrop = false;
        video.waitForFirstFrame = true;
        video.errorReceived += (v, msg) => Debug.LogError("[Splash] 영상 오류: " + msg);
        video.Prepare();

        float waited = 0f;
        while (!video.isPrepared && waited < maxWait)
        {
            waited += Time.unscaledDeltaTime;
            yield return null;
        }

        if (video.isPrepared)
        {
            yield return null;
            yield return null;

            video.Play();

            float wait2 = 0f;
            while (!video.isPlaying && wait2 < 3f)
            {
                wait2 += Time.unscaledDeltaTime;
                yield return null;
            }

            float played = 0f;
            while (video.isPlaying && played < 10f)
            {
                played += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        SceneManager.LoadScene(nextScene);
    }
}