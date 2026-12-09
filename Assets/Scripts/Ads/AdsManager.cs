using System;
using GoogleMobileAds.Api;
using UnityEngine;

// all ads in one place. ONLY Google TEST ids here, never real ones while testing!
public class AdsManager : MonoBehaviour
{
    public static AdsManager instance;

#if UNITY_ANDROID
    const string bannerId = "ca-app-pub-3940256099942544/6300978111";
    const string interstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string rewardedId = "ca-app-pub-3940256099942544/5224354917";
#else
    const string bannerId = "ca-app-pub-3940256099942544/2934735716";
    const string interstitialId = "ca-app-pub-3940256099942544/4411468910";
    const string rewardedId = "ca-app-pub-3940256099942544/1712485313";
#endif

    public float interstitialGap = 180f; // 3 minutes between interstitials

    BannerView banner;
    InterstitialAd interstitial;
    RewardedAd rewarded;
    float lastInterstitialTime = -1000f;
    bool ready = false;
    bool wantBanner = false;

    // makes the manager the first time someone needs it
    public static AdsManager Get()
    {
        if (instance == null)
        {
            instance = new GameObject("AdsManager").AddComponent<AdsManager>();
            DontDestroyOnLoad(instance.gameObject);
        }
        return instance;
    }

    void Start()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true; // callbacks come on the Unity thread
        MobileAds.Initialize(status =>
        {
            Debug.Log("Ads ready");
            ready = true;
            LoadInterstitial();
            LoadRewarded();
            if (wantBanner) ShowBanner();
        });
    }

    // ---------- banner: only in the menu ----------
    public void ShowBanner()
    {
        wantBanner = true;
        if (!ready) return; // will show after Initialize
        if (banner == null)
        {
            banner = new BannerView(bannerId, AdSize.Banner, AdPosition.Bottom);
            banner.LoadAd(new AdRequest());
        }
        banner.Show();
    }

    public void HideBanner()
    {
        wantBanner = false;
        if (banner != null) banner.Hide();
    }

    // ---------- interstitial: only between levels ----------
    void LoadInterstitial()
    {
        InterstitialAd.Load(interstitialId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.Log("Interstitial not loaded: " + error);
                return;
            }
            interstitial = ad;
        });
    }

    // shows the ad if 3 minutes passed, then calls "after" (load next level)
    public void ShowInterstitialBetweenLevels(Action after)
    {
        bool timeOk = Time.realtimeSinceStartup - lastInterstitialTime >= interstitialGap;
        if (!timeOk || interstitial == null || !interstitial.CanShowAd())
        {
            after();
            return;
        }
        lastInterstitialTime = Time.realtimeSinceStartup;
        interstitial.OnAdFullScreenContentClosed += () =>
        {
            interstitial.Destroy();
            interstitial = null;
            LoadInterstitial(); // next one for later
            after();
        };
        interstitial.OnAdFullScreenContentFailed += err =>
        {
            interstitial = null;
            LoadInterstitial();
            after();
        };
        interstitial.Show();
    }

    // ---------- rewarded: +1 heart ----------
    void LoadRewarded()
    {
        RewardedAd.Load(rewardedId, new AdRequest(), (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.Log("Rewarded not loaded: " + error);
                return;
            }
            rewarded = ad;
            rewarded.OnAdFullScreenContentClosed += () =>
            {
                rewarded = null;
                LoadRewarded();
            };
        });
    }

    public bool RewardedReady()
    {
        return rewarded != null && rewarded.CanShowAd();
    }

    // the bonus is given ONLY inside the reward callback, not when the ad closes
    public void ShowRewarded(Action giveBonus)
    {
        if (!RewardedReady()) return;
        rewarded.Show(reward =>
        {
            Debug.Log("Reward earned: " + reward.Amount);
            giveBonus();
        });
    }
}
