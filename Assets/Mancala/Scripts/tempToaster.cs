using DG.Tweening;
using EasyUI.Toast;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tempToaster : MonoBehaviour
{
    public Transform TrnLight;
    private void OnEnable()
    {
        this.Eff();
    }

    private void Eff()
    {
        this.TrnLight.localPosition = new Vector3(-430f, 0f);
        if(this.TrnLight != null )
        this.TrnLight.DOLocalMove(new Vector3(460f, 0), 2f, false).SetEase(Ease.InOutExpo).SetDelay(0.5f).OnComplete(new TweenCallback(this.Eff));
    }

    public void dummyNotice()
    {
        Toast.Show("Under Construction ;)");
    }

    private void OnDestroy()
    {
        DOTween.Kill(TrnLight);
    }

    public void QuitApp()
    {
        Application.Quit();
    }
}
