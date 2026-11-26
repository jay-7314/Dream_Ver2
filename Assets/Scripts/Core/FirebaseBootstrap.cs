using Firebase;
using Firebase.Auth;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FirebaseBootstrap : MonoBehaviour
{
    static FirebaseBootstrap instance;

    bool ready;
    bool uploading;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    void OnDestroy()
    {
        if (instance == this) SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    async void Start()
    {
        if (instance != this) return;

        try
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();

            if (status != DependencyStatus.Available)
            {
                Debug.LogError("[Firebase] 사용할 수 없음: " + status);
                return;
            }

            FirebaseAuth auth = FirebaseAuth.DefaultInstance;

            if (auth.CurrentUser != null)
            {
                Debug.Log("[Firebase] 기존 로그인 UID: " + auth.CurrentUser.UserId);
            }
            else
            {
                AuthResult result = await auth.SignInAnonymouslyAsync();
                Debug.Log("[Firebase] 새 익명 로그인 UID: " + result.User.UserId);
            }

            await CloudSave.SyncAll();
            ready = true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("[Firebase] 오류: " + e.Message);
        }
    }

    void OnSceneUnloaded(Scene scene)
    {
        Upload();
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) Upload();
    }

    void OnApplicationQuit()
    {
        Upload();
    }

    async void Upload()
    {
        if (!ready || uploading) return;
        if (!SaveData.HasActiveSlot || SaveData.IsTemporary) return;

        int slot = SaveData.CurrentSlot;
        if (!SaveData.HasSlot(slot)) return;

        uploading = true;
        try
        {
            await CloudSave.UploadSlot(slot);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[CloudSave] 자동 업로드 실패: " + e.Message);
        }
        finally
        {
            uploading = false;
        }
    }
}