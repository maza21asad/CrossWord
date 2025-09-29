using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine.UI;
using DG.Tweening;

public class PlayFabLogin : MonoBehaviour
{
    public string playerName;
    public InputField userNamer;

    public GameObject authenticationMenu, mainMenuPanel;


    public void LoginWithName()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = userNamer.text,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    public void OnLoginSuccess(LoginResult result)
    {
        Debug.Log(result.ToString());

        authenticationMenu.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            mainMenuPanel.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutSine);
        });
    }

    public void OnLoginFailure(PlayFabError error)
    {
        Debug.LogWarning(error.ToString());
    }
}
