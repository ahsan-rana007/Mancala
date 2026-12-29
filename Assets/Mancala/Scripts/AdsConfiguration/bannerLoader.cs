using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bannerLoader : MonoBehaviour
{
    void Start()
    {
        //StartCoroutine(timerSecond());
        
    }




    private void OnDestroy()
    {
        AdsManager.instance.DestroyBannerAd();
    }


    IEnumerator timerSecond()
    {
        yield return new WaitForSeconds(1f);
        if (AdsManager.instance.bannerAvailable())
        {
            AdsManager.instance.LoadBannerAd();
            yield return null;
        }
        Debug.Log("yes");
        timerSecond();

    }

}
