using UnityEngine;
using GoogleMobileAds.Api;
using EasyUI.Toast;
using UnityEngine.SceneManagement;

public class AdsManager : MonoBehaviour
{
    public static AdsManager instance;
    //[SerializeField] MainMenuGUI mainMenu;
    //[SerializeField] PhotonGameManager gameScene;



    //    // original IDs
    string appID = "YOUR_ADMOB_APP_ID";

    string bannerID = "YOUR_ADMOB_AD_UNIT_ID";
    string interstitialID = "YOUR_ADMOB_AD_UNIT_ID";
    string rewardedID = "YOUR_ADMOB_AD_UNIT_ID";

#if UNITY_ANDROID
    string bannerID = "YOUR_ADMOB_AD_UNIT_ID";
    string interstitialID = "YOUR_ADMOB_AD_UNIT_ID";
    string rewardedID = "YOUR_ADMOB_AD_UNIT_ID";




    // testing IDs
    //    string appID = "YOUR_ADMOB_APP_ID";

    //#if UNITY_ANDROID
    //    string bannerID = "YOUR_ADMOB_AD_UNIT_ID";
    //    string interstitialID = "YOUR_ADMOB_AD_UNIT_ID";
    //    string rewardedID = "YOUR_ADMOB_AD_UNIT_ID";

#elif UNITY_IOS
    string bannerID = "";
    string interstitialID = "";
    string rewardedID = "";
    string nativeID = "";
#endif

    BannerView bannerView;
    InterstitialAd interstitialAd;
    RewardedAd rewardedAd;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(InitializationStatus =>
        {
            print("ads are initialized");
        });
        loadRewarded();
        loadInterstitial();

        //LoadbannerAd();
        //LoadIntAd();
    }


    //public void LoadbannerAd()
    //{
    //    Advertisements.Instance.GetBannerAdvertisers();
    //}

    //public void showBannerReviewed()
    //{
    //    if(Advertisements.Instance.IsBannerOnScreen())
    //    {
    //        Advertisements.Instance.ShowBanner(BannerPosition.TOP, BannerType.Banner);
    //    }
    //}


    //public void LoadIntAd()
    //{
    //    Advertisements.Instance.GetInterstitialAdvertisers();
    //}

    //public void showIntAd()
    //{
    //    if(Advertisements.Instance.IsInterstitialAvailable())
    //    {
    //        Advertisements.Instance.ShowInterstitial();
    //    }
    //}



    #region banner

    public void LoadBannerAd()
    {
        //creat banner
        createBannerView();

        //listen to banner event
        listenToBannerEvents();

        //load banner
        if (bannerView == null)
        {
            createBannerView();
        }

        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");

        print("loading  banner ad !!");
        bannerView.LoadAd(adRequest);   //show banner ads on screen
    }
    void createBannerView()
    {
        if (bannerView != null)
        {
            DestroyBannerAd();
        }
        bannerView = new BannerView(bannerID, AdSize.Banner, AdPosition.Top);

    }

    public bool bannerAvailable()
    {
        if(bannerView == null)
        {
            return false;
        }
        else
            return true;
    }

    void listenToBannerEvents()
    {
        // Raised when an ad is loaded into the banner view.
        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : "
                + bannerView.GetResponseInfo());
        };
        // Raised when an ad fails to load into the banner view.
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : "
                + error);
        };
        // Raised when the ad is estimated to have earned money.
        bannerView.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Banner view paid {0} {1}." +
                adValue.Value +
                adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        bannerView.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        bannerView.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        bannerView.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        bannerView.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }

    public void DestroyBannerAd()
    {
        if (bannerView != null)
        {
            print("destroying banner ads!!");
            bannerView.Destroy();
            bannerView = null;
        }
    }

    #endregion



    #region interstitial
    public void loadInterstitial(int i = 0)
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");



        InterstitialAd.Load(interstitialID, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Toast.Show("Ad failed to load!", 2f);
                print("Interstitial ad failed to load" + error);
                if (i == 1)
                {
                    Scene scene = SceneManager.GetActiveScene();
                    SceneManager.LoadScene(scene.buildIndex + 1);
                }
                return;
            }

            print("interstitial ad loaded" + ad.GetResponseInfo());
            interstitialAd = ad;
            InterstitialEvents(interstitialAd, i);
        });


    }

    public void showInterstitialAd(int i)
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        else
        {
            loadInterstitial(i);
            Toast.Show("Loading ad", 2f);
            interstitialAd.Show();
        }
    }

    public bool canShowAd()
    {
        if (interstitialAd.CanShowAd())
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void InterstitialEvents(InterstitialAd ad, int i)
    {
        // Raised when the ad is estimated to have earned money.
        interstitialAd.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Interstitial ad paid {0} {1}." +
                adValue.Value +
                adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        interstitialAd.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        interstitialAd.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        interstitialAd.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        interstitialAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
            loadInterstitial();
        };
        // Raised when the ad failed to open full screen content.
        interstitialAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content " +
                           "with error : " + error);
            loadInterstitial();
        };
    }
    #endregion

    #region rewarded
    public void loadRewarded()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");

        RewardedAd.Load(rewardedID, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Toast.Show("Ad failed to load!", 2f);
                print("rewarded failed to load" + error.GetResponseInfo());
                return;
            }
            print("rewarded ad load success");
            rewardedAd = ad;
            eventsRewarded(rewardedAd);
        });

    }

    public void showRewarded(int i)
    {
        //for detecting which class is calling this function
        System.Diagnostics.StackTrace stacktrace = new System.Diagnostics.StackTrace();
        string methodName = stacktrace.GetFrame(1).GetMethod().Name;
        string className = stacktrace.GetFrame(1).GetMethod().DeclaringType.Name;
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                print("give rewards to player!");

                //rewards to be given here
                if (i == 1)
                {
                    Scene scene = SceneManager.GetActiveScene();
                    SceneManager.LoadScene(scene.buildIndex);
                    //UnityEngine.SceneManagement.SceneManager.LoadScene(3);
                }

            });
        }
        else
        {
            loadRewarded();
            rewardedAd.Show((Reward reward) =>
            {
                print("give rewards to player!");

                //rewards to be given here
                if (i == 1)
                {

                }

            });
            //Toast.Show("Ad not ready Yet", 2f);
            //print("rewarded ad not ready");
        }
        //loadRewarded();
    }

    //public void showRewardedAn()
    //{
    //    //for detecting which class is calling this function
    //    System.Diagnostics.StackTrace stacktrace = new System.Diagnostics.StackTrace();
    //    string methodName = stacktrace.GetFrame(1).GetMethod().Name;
    //    string className = stacktrace.GetFrame(1).GetMethod().DeclaringType.Name;
    //    if (rewardedAd != null && rewardedAd.CanShowAd())
    //    {


    //        rewardedAd.Show((Reward reward) =>
    //        {
    //            print("give rewards to player!");
    //            mainMenu.adFreeCoinButton();

    //        });
    //    }
    //    else
    //    {
    //        loadRewarded();
    //        rewardedAd.Show((Reward reward) =>
    //        {
    //            print("give rewards to player!");
    //            mainMenu.adFreeCoinButton();

    //        });

    //        Toast.Show("Ad not ready Yet", 2f);
    //        print("rewarded ad not ready");
    //    }
    //    loadRewarded();
    //}


    public void eventsRewarded(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Rewarded ad paid {0} {1}." +
                adValue.Value +
                adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);
        };
    }


    #endregion

}
