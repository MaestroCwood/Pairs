using System;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class BtnRewarded : MonoBehaviour
{
    Button btnRewarded;
    [SerializeField] PictureManager pictureManager;
    private void Awake()
    {
        btnRewarded = GetComponent<Button>();

        YG2.onRewardAdv += OnRewardedAdw;
        YG2.onCloseRewardedAdv += OnRewardedClose;
        YG2.onErrorRewardedAdv += OnrewardedError;
    }
    void Start()
    {
        btnRewarded.interactable = false;
        btnRewarded.onClick.AddListener(() =>
        {   
           
            btnRewarded.interactable = true;
            YG2.RewardedAdvShow("0");
        }) ;
        Invoke("EnebledBtn", 5f);       
    }

    private void OnDisable()
    {
        YG2.onRewardAdv -= OnRewardedAdw;
        YG2.onCloseRewardedAdv -= OnRewardedClose;
        YG2.onErrorRewardedAdv -= OnrewardedError;
    }

    private void OnrewardedError()
    {
        Invoke("StartGameIfErrorRewarded", 5f);
    }

    private void OnRewardedClose()
    {
        Invoke("StartGameIfErrorRewarded", 5f);
    }

    private void OnRewardedAdw(string obj)
    {
        OnClickRewarded();
        Debug.Log("OnRewardedAdw!");
    }

    void EnebledBtn()
    {
        btnRewarded.interactable = true;
    }

    void OnClickRewarded()
    {
      if (!pictureManager.isStartGame) return;
        pictureManager.ToggleBoolStartGame(false);
        GameEvents.OnRewardedBtnClick?.Invoke();
    }
        
   

    void StartGameIfErrorRewarded()
    {
        pictureManager.ToggleBoolStartGame(true);
    }
}
