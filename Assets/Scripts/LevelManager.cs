using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

[Serializable]
public struct AllLevels
{
    public AnswerLetterWithLevelWise[] levels;
    public int levelIndex;
    
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public int answerCount;

    public static event Action OnLevelChanged;

    public AllLevels allLevels;
    public int currentLevelIndex;

    public GameObject gameWinPanel;
    public float trophyCount, coinScoreCount;
    public Text trophyTextUi, trophyTextWinUi, coinScoreTextUI, coinScoreTextWinUi;

    public bool isLevelCompleted;
    public MainController mainController;
    public GameObject loadingPanel;

    private int trophyCountInt;
    public AnswerLetterWithLevelWise answerLetterWithLevelWise;
    public WordBlock[] wordBlocks;
    public int numberOfWordBlock;

    public bool isVibrating;
    public GameObject vibrationButton;
    public Sprite vibrateONSprite, vibrateOFFSprite;
    public int currentLevelNumber;
    public Text levelNumberTextAtStart , levelNumberTextAtNewStart, levelNumberUIText;
    public GameObject newStartPanel;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            //DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        SetLevelNumber();

    }


    private void OnEnable() => WordBlock.OnAnswerCount += AnswerCounterFunc;
    private void OnDisable() => WordBlock.OnAnswerCount -= AnswerCounterFunc;


    private void Update()
    {
        for (int i = 0; i < numberOfWordBlock; i++)
        {
            wordBlocks[i].enabled = true;
        }
    }

    private void FixedUpdate()
    {
        if (!isLevelCompleted && mainController.isStarted)
        {
            trophyCount -= Time.fixedDeltaTime;
            trophyCountInt = Mathf.Max(0, Mathf.FloorToInt(trophyCount));
            trophyTextUi.text = trophyCountInt.ToString();
        }
    }

    public void SetLevelNumber()
    {
        answerLetterWithLevelWise.levelNumber = currentLevelNumber;
        levelNumberTextAtStart.text = answerLetterWithLevelWise.levelNumber.ToString();
       
        levelNumberUIText.text = answerLetterWithLevelWise.levelNumber.ToString();
    }

    public void AnswerCounterFunc()
    {
        answerCount++;
        coinScoreCount += Random.Range(10, 30);
        coinScoreTextUI.text = coinScoreCount.ToString();

        if (answerCount >= answerLetterWithLevelWise.totalAnswerCount)
        {
            gameWinPanel.transform.DOScale(Vector3.one, 0.6f)
                .SetEase(Ease.OutSine)
                .SetDelay(2f)
                .OnComplete(() =>
                {
                    trophyTextWinUi.text = trophyCountInt.ToString();
                    coinScoreTextWinUi.text = coinScoreCount.ToString();
                    isLevelCompleted = true;
                });
        }
    }

    public void NewLevelNextPanelFunc()
    {
       
       
        gameWinPanel.transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.OutSine).SetDelay(0.3f).OnComplete(() =>
        {
            newStartPanel.transform.DOScale(Vector3.one, 0.5f)
               .SetEase(Ease.OutSine).OnComplete(() =>
               {
                   currentLevelNumber++;
                   levelNumberTextAtNewStart.text = currentLevelNumber.ToString();
                   SetLevelNumber();
               });
        });
    }

    public void NextLevel()
    {
        StartCoroutine(WaitLoading());
    }


    public void VibrationFunc()
    {
        if (!LevelManager.instance.isVibrating)
        {
            LevelManager.instance.isVibrating = true;
            LevelManager.instance.vibrationButton.GetComponent<Image>().sprite = LevelManager.instance.vibrateONSprite;
        }
        else if (LevelManager.instance.isVibrating)
        {
            LevelManager.instance.isVibrating = false;
            LevelManager.instance.vibrationButton.GetComponent<Image>().sprite = LevelManager.instance.vibrateOFFSprite;
        }
    }

    /* public IEnumerator WaitLoading()
     {
         currentLevelIndex++;
         if (currentLevelIndex >= allLevels.levels.Length)
             currentLevelIndex = 0;

         answerLetterWithLevelWise = allLevels.levels[currentLevelIndex];
         mainController.newGameLevel = answerLetterWithLevelWise;

         gameWinPanel.transform.DOScale(Vector3.zero, 0.4f)
             .SetEase(Ease.OutSine)
             .OnComplete(() =>
             {
                 trophyTextWinUi.text = string.Empty;
                 coinScoreTextWinUi.text = string.Empty;
                 isLevelCompleted = false;
                 answerCount = 0;
             });

         yield return new WaitForSeconds(0.2f);

         Pan.instance.Load(answerLetterWithLevelWise);

         //WordRegion.instance.Load(answerLetterWithLevelWise);

         yield return null;
         yield return new WaitForEndOfFrame();

         if (WordBlock.instance != null)
         {
             WordBlock.instance.LetterBlockPositioningFunc();
         }
         else
         {
             Debug.LogWarning("WordBlock instance এখনো তৈরি হয়নি!");
         }

         OnLevelChanged?.Invoke();

         loadingPanel.SetActive(false);
     }*/



    private IEnumerator WaitLoading()
    {
        loadingPanel.SetActive(true);

        foreach (var go in Pan.instance.letterTexts)
        {
            if (go != null)
                Destroy(go.gameObject);
        }
        Pan.instance.letterTexts.Clear();

        foreach (var wb in wordBlocks)
        {
            foreach (var bbc in wb.blankBlockClone)
            {
                Destroy(bbc);
            }
               wb.blankBlockClone.Clear();
        }

           

        yield return new WaitForSeconds(1.3f);

        currentLevelIndex++;
        if (currentLevelIndex >= allLevels.levels.Length)
            currentLevelIndex = 0;

        answerLetterWithLevelWise = allLevels.levels[currentLevelIndex];
        mainController.newGameLevel = answerLetterWithLevelWise;

        newStartPanel.transform.DOScale(Vector3.zero, 0.4f)
            .SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                trophyTextWinUi.text = string.Empty;
                trophyCount = 180;
                coinScoreTextWinUi.text = string.Empty;
                isLevelCompleted = false;
                answerCount = 0;
                loadingPanel.SetActive(false);

               
            });

        yield return new WaitForSeconds(0.2f);

        Pan.instance.Load(answerLetterWithLevelWise);

        foreach(var wb in wordBlocks)
        {
            wb.LetterBlockPositioningFunc();
            wb.answerData[0].isMatched = false;

           
        }

        //WordRegion.instance.Load(answerLetterWithLevelWise); // eta 128 no. Line
       
        OnLevelChanged?.Invoke();

       
    }

    /* private IEnumerator WaitLoading()
     {
         loadingPanel.SetActive(true);

         foreach (var go in Pan.instance.letterTexts)
         {
             Destroy(go.gameObject);
         }

         yield return new WaitForSeconds(1.3f);

         currentLevelIndex++;
         if (currentLevelIndex >= allLevels.levels.Length)
             currentLevelIndex = 0;


         answerLetterWithLevelWise = allLevels.levels[currentLevelIndex];
         mainController.newGameLevel = allLevels.levels[currentLevelIndex];


         OnLevelChanged?.Invoke();

         gameWinPanel.transform.DOScale(Vector3.zero, 0.4f)
             .SetEase(Ease.OutSine)
             .OnComplete(() =>
             {
                 trophyTextWinUi.text = string.Empty;
                 coinScoreTextWinUi.text = string.Empty;
                 isLevelCompleted = false;
                 answerCount = 0;


             });

         //Pan.instance.Load(mainController.newGameLevel);

         loadingPanel.SetActive(false);

         yield return new WaitForSeconds(0.2f);
         Pan.instance.Load(answerLetterWithLevelWise);
         //WordRegion.instance.Load(gameLevel);
         WordRegion.instance.Load(answerLetterWithLevelWise);
     }*/
}
