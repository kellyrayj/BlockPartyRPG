using System;
using System.Collections;
using UnityEngine;
// using Brave;

public class PlatformManager : MonoBehaviour
{
    // [ClearOnReload]
    public static PlatformManager Instance;

    [SerializeField] private bool _isMobile;
    public bool IsMobile => _isMobile;

#if POKI && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    public static extern bool IsMobileBrowser();
#else
    public static bool IsMobileBrowser() { return false; }
#endif

    public delegate void RewardedAdEventHandler(bool success);
    public event RewardedAdEventHandler RewardedAdCompleted;

    public delegate void MidrollAdEventHandler(bool success);
    public event MidrollAdEventHandler MidrollAdCompleted;

    private bool _gamePlayStarted;
    [SerializeField] private bool _logStartAndStop;

    public string LanguageCode { get; private set; }
    public static Action<string> LanguageCodeSwitched;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);

#if POKI
        #if !UNITY_EDITOR
            _isMobile = IsMobileBrowser();
        #endif
        PokiUnitySDK.Instance.init();
        StartCoroutine(WaitForPokiSDK());
#endif
    }

    IEnumerator WaitForPokiSDK()
    {
#if POKI
        while (PokiUnitySDK.Instance == null)
        {
            yield return null;
        }
        SetLanguageCode();
#else
        // If not a POKI build, this coroutine does nothing.
        yield return null;
#endif
    }

    public void ForceSetLanguageCode(string code)
    {
        LanguageCode = code;
        LanguageCodeSwitched?.Invoke(LanguageCode);
    }

    public void SetLanguageCode()
    {
#if POKI
        LanguageCode = PokiUnitySDK.Instance.getLanguage();
        LanguageCodeSwitched?.Invoke(LanguageCode);
#endif
    }

    public void GameplayStart()
    {
        if (_gamePlayStarted) return;
#if UNITY_EDITOR
        if (_logStartAndStop)
        {
            Debug.Log("GamePlay Start");
        }
#elif POKI
        PokiUnitySDK.Instance.gameplayStart();
#endif
        _gamePlayStarted = true;
    }



    public void GameplayStop()
    {
        if (!_gamePlayStarted) return;
#if UNITY_EDITOR
        if (_logStartAndStop)
        {
            Debug.Log("GamePlay Stop");
        }
#elif POKI
        PokiUnitySDK.Instance.gameplayStop();
#endif
        _gamePlayStarted = false;
    }

    public void RequestRewardedAd()
    {
        // BraveAudioManager.Instance.MuteAudio();
#if UNITY_EDITOR
        HandleRewardedAd(true);
#elif POKI
        PokiUnitySDK.Instance.rewardedBreakCallBack = HandleRewardedAd;
        PokiUnitySDK.Instance.rewardedBreak();
#endif
    }

    private void HandleRewardedAd(bool success)
    {
        RewardedAdCompleted?.Invoke(success);
        // BraveAudioManager.Instance.ResumeAudio();
    }

    public void RequestMidrollAd()
    {
        // BraveAudioManager.Instance.MuteAudio();
        if (_isMobile)
        {
            HandleMidrollAd();
        }
        else
        {
#if UNITY_EDITOR
            HandleMidrollAd();
#elif POKI
            PokiUnitySDK.Instance.commercialBreakCallBack = HandleMidrollAd;
            PokiUnitySDK.Instance.commercialBreak();
#endif
        }
    }

    private void HandleMidrollAd()
    {
        MidrollAdCompleted?.Invoke(true);
        // BraveAudioManager.Instance.ResumeAudio();
    }

    public bool IsShowingAd()
    {
#if POKI
        return PokiUnitySDK.Instance.isShowingAd;
#else
        return false;
#endif
    }
}