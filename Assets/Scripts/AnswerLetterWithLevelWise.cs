using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct AnswerLetterData
{
    public int wordNumber;
    public string answerText;
    public Sprite[] letterImage;
    public Vector2[]  targetPositions;
    public Vector2[]  laterBlockPositions;
}

[CreateAssetMenu(fileName = "Scriptable", menuName = "Scriptable/AnswerData")]
public class AnswerLetterWithLevelWise : ScriptableObject
{
   public AnswerLetterData[] answerLetterData;
    public GameObject cell;

    public string word;
    public string answers;
    public string validWords;

    public int totalAnswerCount;

    public int levelNumber;

}
