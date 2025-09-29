using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject loadingPanel;
    public Text coinText;

    public GameObject instructionMenu, mainMenuPanel;
    public GameObject[] instructionIndexs;


    public void OnClickOpenInstructionButton()
    {
        mainMenuPanel.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            instructionMenu.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutSine);
        });
    }

    public void OnClickInstructionWiseButton(int index)
    {
        instructionIndexs[index-1].transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            instructionIndexs[index].transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutSine);
        });
    }

    public void OnClickPlayButton(int carNUmb)
    {
        StartCoroutine(WaitLoading());
        //PlayerPrefs.SetString("CoinScore", coinText.text);
        //PlayerPrefs.Save();

        PlayerPrefs.SetInt("SelectedCarNUmber", carNUmb);
        PlayerPrefs.Save();
       
    }


    private IEnumerator WaitLoading()
    {
        loadingPanel.SetActive(true);
        yield return new WaitForSeconds(1.3f);
        SceneManager.LoadScene(1);
    }

}
