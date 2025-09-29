using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Unity.VisualScripting;

[Serializable]
public struct AnswerData
{
   
    public int howManyAnswer;
    public GameObject[] letterBlocks;
    public int numberOfLetterBlock;
    public GameObject[] blockVFX;
    public List<Vector2> initialPosition;
    public List<Vector3> initialScale;
    //public Transform[] targetPositions;
    public GameObject congratulationMessage;
    public AudioClip congratulationAudio, letterMoveClip;
    public bool isMatched;

}

public class WordBlock : MonoBehaviour
{

    public static event Action OnAnswerCount;
    public static WordBlock instance;

    public AnswerData[] answerData;

    public LineDrawer lineDrawer;
    public AudioSource audioSource;
    public Transform parentPoint;
    public List<GameObject> blankBlockClone;
    public bool isMatched;

    [Header("Which word is this (0,1,2...)")]
    public int wordIndex;
   



    private void Awake()
    {
        instance = this;
        LetterBlockPositioningFunc();
    }

    private void OnEnable()
    {
        LineDrawer.OnCheckAnswer += LineDrawer_OnCheckAnswer;
        MainController.OnLevelStarted += MainController_OnLevelStarted;
        LevelManager.OnLevelChanged += LevelManager_OnLevelChanged;
    }

    private void OnDisable()
    {
        LineDrawer.OnCheckAnswer -= LineDrawer_OnCheckAnswer;
        MainController.OnLevelStarted -= MainController_OnLevelStarted;
        LevelManager.OnLevelChanged -= LevelManager_OnLevelChanged;
    }

    private void MainController_OnLevelStarted() => LetterBlockPositioningFunc();
    private void LevelManager_OnLevelChanged() => LetterBlockPositioningFunc();

    public void LetterBlockPositioningFunc()
    {
        InitialPositionSetUpFunc();
        InitialScaleFunc();
        SetupWord(wordIndex);
    }

    public void InitialPositionSetUpFunc()
    {
        var data = answerData[0];
        for (int i = 0; i < data.letterBlocks.Length; i++)
        {
            if (data.letterBlocks[i] != null)
            {
                data.letterBlocks[i].GetComponent<RectTransform>().anchoredPosition = data.initialPosition[i];
            }
        }
    }

    public void InitialScaleFunc()
    {
        var data = answerData[0];
        for (int i = 0; i < data.letterBlocks.Length; i++)
        {
            if (data.letterBlocks[i] != null)
            {
                data.letterBlocks[i].GetComponent<RectTransform>().localScale = data.initialScale[i];
            }
        }
    }


    public void SetupWord(int index)
    {
        var answerLevel = LevelManager.instance.answerLetterWithLevelWise;
        int wordLength = answerLevel.answerLetterData[index].letterImage.Length;

        for (int i = 0; i < answerData[0].letterBlocks.Length; i++)
        {
            if (i < wordLength)
            {
                answerData[0].letterBlocks[i].SetActive(true);
                answerData[0].letterBlocks[i].GetComponent<Image>().sprite =
                    answerLevel.answerLetterData[index].letterImage[i];
            }
            else
            {
                answerData[0].letterBlocks[i].SetActive(false);
            }
        }


        foreach (var clone in blankBlockClone)
        {
            Destroy(clone);
        }
        blankBlockClone.Clear();

        // Setup blank positions (safe: won't exceed positions length)
        var positions = answerLevel.answerLetterData[index].laterBlockPositions;
        int loopCount = Mathf.Min(wordLength, positions.Length);

        for (int j = 0; j < loopCount; j++)
        {
            var letterCell = Instantiate(answerLevel.cell, parentPoint);
            letterCell.GetComponent<RectTransform>().anchoredPosition = positions[j];
            blankBlockClone.Add(letterCell);
        }

        //// Blank positions setup
        //var positions = answerLevel.answerLetterData[index].laterBlockPositions;
        //for (int j = 0; j < wordLength; j++)
        //{
        //    var letterCell = Instantiate(answerLevel.cell, parentPoint);
        //    letterCell.GetComponent<RectTransform>().anchoredPosition = positions[j];

        //    blankBlockClone.Add(letterCell);
        //}
    }


   /* public void SetupWord(int index)
    {
        var data = answerData[0];
        var answerLevel = LevelManager.instance.answerLetterWithLevelWise;

        for (int i = 0; i < data.letterBlocks.Length; i++)
        {
            data.letterBlocks[i].GetComponent<Image>().sprite =
                answerLevel.answerLetterData[index].letterImage[i];
        }

        var positions = answerLevel.answerLetterData[index].laterBlockPositions;
        for (int j = 0; j < positions.Length; j++)
        {
            var letterCell = Instantiate(answerLevel.cell, parentPoint);
            letterCell.GetComponent<RectTransform>().anchoredPosition = positions[j];
            blankBlockClone.Add(letterCell);
        }
    }*/

    private void LineDrawer_OnCheckAnswer()
    {
        var data = answerData[0];
        var answerLevel = LevelManager.instance.answerLetterWithLevelWise;

        if (lineDrawer.textPreview.text.text == answerLevel.answerLetterData[wordIndex].answerText
            && !data.isMatched && !isMatched)
        {
            data.isMatched = true;
            isMatched = true;
            StartCoroutine(WaitLetterActive(wordIndex));
        }
    }

    private IEnumerator WaitLetterActive(int targetPositionIndex)
    {
        var data = answerData[0];

        for (int i = 0; i < data.letterBlocks.Length; i++)
        {
            int blockIndex = i;

            data.letterBlocks[blockIndex].transform
                .DOScale(Vector3.one * 0.737f, 0.4f).SetEase(Ease.OutSine);

            data.letterBlocks[blockIndex].GetComponent<RectTransform>()
                .DOAnchorPos(LevelManager.instance.answerLetterWithLevelWise
                    .answerLetterData[targetPositionIndex].targetPositions[blockIndex], 0.25f)
                .SetEase(Ease.InSine)
                .OnComplete(() =>
                {
                    foreach (var fx in data.blockVFX)
                    {
                        fx.transform.DOScale(Vector3.one * 146f, 0.1f)
                            .OnComplete(() => { 
                                StartCoroutine(WaitFx()); });
                    }
                    if (LevelManager.instance.isVibrating)
                    {
                        Handheld.Vibrate();
                    }
                   
                    audioSource.PlayOneShot(data.letterMoveClip, 0.8f);

                    data.congratulationMessage.transform
                        .DOScale(Vector3.one * 0.76f, 0.2f).SetEase(Ease.OutSine).SetDelay(1)
                        .OnComplete(() =>
                        {
                            audioSource.PlayOneShot(data.congratulationAudio, 0.9f);
                            data.congratulationMessage.transform
                                .DOScale(Vector3.zero, 0.5f).SetEase(Ease.Linear).SetDelay(1.3f);

                            OnAnswerCount?.Invoke();
                        });
                });
        }
        yield return new WaitForSeconds(0.6f);
    }

    private IEnumerator WaitFx()
    {
        yield return new WaitForSeconds(0.6f);
        foreach (var fx in answerData[0].blockVFX)
        {
            fx.SetActive(false);
        }
    }


   

    /*public static event Action OnAnswerCount;
    public static WordBlock instance;

    public AnswerData[] answerData;
    
    public LineDrawer lineDrawer;
    public AudioSource audioSource;
    public Transform parentPoint;
    public List<GameObject> blankBlockClone;

    [Header("Which word is this (0,1,2...)")]
    public int wordIndex;

    private void Awake()
    {
        instance = this;
        LetterBlockPositioningFunc();

       
    }

    private void Start()
    {
       

        LetterBlockPositioningFunc();
    }

    private void OnEnable()
    {
        LineDrawer.OnCheckAnswer += LineDrawer_OnCheckAnswer;
        MainController.OnLevelStarted += MainController_OnLevelStarted;
    }

    private void OnDisable()
    {
        LineDrawer.OnCheckAnswer -= LineDrawer_OnCheckAnswer;
        LevelManager.OnLevelChanged -= LevelManager_OnLevelChanged;
    }

    private void MainController_OnLevelStarted()
    {
        LetterBlockPositioningFunc();
    }

    private void LevelManager_OnLevelChanged()
    {
        LetterBlockPositioningFunc();
    }

    public void LetterBlockPositioningFunc()
    {
        InitialPositionSetUpFunc();
        InitialScaleFunc();
        SetupWord(wordIndex);
    }


    public void InitialPositionSetUpFunc()
    {
        if (answerData != null && answerData.Length > 0 && answerData[0].letterBlocks != null)
        {
            for (int i = 0; i < answerData[0].letterBlocks.Length; i++)
            {
                if (answerData[0].letterBlocks[i] != null)
                {
                    answerData[0].letterBlocks[i].GetComponent<RectTransform>().anchoredPosition = answerData[0].initialPosition[i];
                }
            }
        }
    }


    public void InitialScaleFunc()
    {
        if (answerData != null && answerData.Length > 0 && answerData[0].letterBlocks != null)
        {
            for (int i = 0; i < answerData[0].letterBlocks.Length; i++)
            {
                if (answerData[0].letterBlocks[i] != null)
                {
                    answerData[0].letterBlocks[i].GetComponent<RectTransform>().localScale = answerData[0].initialScale[i];
                }
            }
        }
    }

   

    public void SetupWord(int index)
    {
        var answerLevel = LevelManager.instance.answerLetterWithLevelWise;

        for (int i = 0; i < answerData[0].numberOfLetterBlock; i++)
        {
            answerData[0].letterBlocks[i].GetComponent<Image>().sprite =
                answerLevel.answerLetterData[index].letterImage[i];
        }

        var positions = answerLevel.answerLetterData[index].laterBlockPositions;
        for (int j = 0; j < positions.Length; j++)
        {
            var letterCell = Instantiate(answerLevel.cell, parentPoint);
            letterCell.GetComponent<RectTransform>().anchoredPosition = positions[j];

            blankBlockClone.Add(letterCell);
        }
    }

    private void LineDrawer_OnCheckAnswer()
    {
        var answerLevel = LevelManager.instance.answerLetterWithLevelWise;

        if (lineDrawer.textPreview.text.text == answerLevel.answerLetterData[wordIndex].answerText
            && !answerData[0].isMatched)
        {
            answerData[0].isMatched = true;
            StartCoroutine(WaitLetterActive(wordIndex));
        }
    }

    private IEnumerator WaitLetterActive(int targetPositionIndex)
    {
        for (int i = 0; i < answerData[0].letterBlocks.Length; i++)
        {
            answerData[0].letterBlocks[i].transform
                .DOScale(Vector3.one * 0.737f, 0.4f).SetEase(Ease.OutSine);

            answerData[0].letterBlocks[i].GetComponent<RectTransform>()
                .DOAnchorPos(LevelManager.instance.answerLetterWithLevelWise
                    .answerLetterData[targetPositionIndex].targetPositions[i], 0.25f)
                .SetEase(Ease.InSine)
                .OnComplete(() =>
                {
                    for (int j = 0; j < answerData[0].blockVFX.Length; j++)
                    {
                        answerData[0].blockVFX[j].transform.DOScale(Vector3.one * 146f, 0.1f)
                            .OnComplete(() => { StartCoroutine(WaitFx()); });
                    }

                    audioSource.PlayOneShot(answerData[0].letterMoveClip, 0.8f);

                    answerData[0].congratulationMessage.transform
                        .DOScale(Vector3.one * 0.76f, 0.2f).SetEase(Ease.OutSine).SetDelay(1)
                        .OnComplete(() =>
                        {
                            audioSource.PlayOneShot(answerData[0].congratulationAudio, 0.9f);
                            answerData[0].congratulationMessage.transform
                                .DOScale(Vector3.zero, 0.5f).SetEase(Ease.Linear).SetDelay(1.3f);

                            OnAnswerCount?.Invoke();
                        });
                });
        }
        yield return new WaitForSeconds(0.6f);
    }

    private IEnumerator WaitFx()
    {
        yield return new WaitForSeconds(0.6f);
        for (int j = 0; j < answerData[0].blockVFX.Length; j++)
        {
            answerData[0].blockVFX[j].SetActive(false);
        }
    }*/
}


