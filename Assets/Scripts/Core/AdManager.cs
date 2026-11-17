using System;
using UnityEngine;
using Unity.Services.LevelPlay;

public class AdManager : MonoBehaviour
{
    static AdManager instance;

    [SerializeField] string appKey;
    [SerializeField] string rewardedAdUnitId;

    LevelPlayRewardedAd rewardedAd;
    Action pendingReward;
    bool initialized;

    void Awake()
    {
        if (instance != null)
        {
            Debug.Log("AdManager 중복 : 제거");
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("AdManager 등록");
    }

    void Start()
    {
        if (instance != this) return;
        Debug.Log("AdManager Start : 앱 키 " + appKey.Length + "자, 광고 단위 " + rewardedAdUnitId.Length + "자");
        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;
        Debug.Log("구독 완료 : Init 호출 직전");
        LevelPlay.Init(appKey);
        Debug.Log("Init 호출 완료");
    }

    void OnInitSuccess(LevelPlayConfiguration config)
    {
        initialized = true;
        Debug.Log("LevelPlay 초기화 성공");
        CreateRewardedAd();
    }

    void OnInitFailed(LevelPlayInitError error)
    {
        Debug.Log("LevelPlay 초기화 실패 : " + error);
    }

    void CreateRewardedAd()
    {
        rewardedAd = new LevelPlayRewardedAd(rewardedAdUnitId);
        rewardedAd.OnAdLoaded += OnAdLoaded;
        rewardedAd.OnAdLoadFailed += OnAdLoadFailed;
        rewardedAd.OnAdRewarded += OnAdRewarded;
        rewardedAd.OnAdClosed += OnAdClosed;
        rewardedAd.LoadAd();
    }

    void OnAdLoaded(LevelPlayAdInfo info)
    {
        Debug.Log("보상형 광고 준비됨");
    }

    void OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.Log("보상형 광고 로드 실패 : " + error);
    }

    void OnAdRewarded(LevelPlayAdInfo info, LevelPlayReward reward)
    {
        Debug.Log("광고 시청 완료 : 보상 지급");

        if (pendingReward != null)
        {
            pendingReward.Invoke();
            pendingReward = null;
        }
    }

    void OnAdClosed(LevelPlayAdInfo info)
    {
        Debug.Log("광고 닫힘 : 다음 광고 불러오기");
        rewardedAd.LoadAd();
    }

    public static bool IsReady()
    {
        return instance != null && instance.rewardedAd != null && instance.rewardedAd.IsAdReady();
    }

    public static void Show(Action onRewarded)
    {
        if (!IsReady()) return;

        instance.pendingReward = onRewarded;
        instance.rewardedAd.ShowAd();
    }

    void OnDestroy()
    {
        if (instance != this) return;

        LevelPlay.OnInitSuccess -= OnInitSuccess;
        LevelPlay.OnInitFailed -= OnInitFailed;
    }
}