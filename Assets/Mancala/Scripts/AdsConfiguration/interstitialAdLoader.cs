using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class interstitialAdLoader : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        AdsManager.instance.showInterstitialAd(0);
    }

}
