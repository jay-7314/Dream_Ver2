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

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (instance != this) return;

        // 휴대폰이 아니면(PC) 광고를 사용하지 않는다
        if (!Application.isMobilePlatform) return;

        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;
        LevelPlay.Init(appKey);
    }

    void OnInitSuccess(LevelPlayConfiguration config)
    {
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