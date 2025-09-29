using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectionController : MonoBehaviour
{
    public Text levelNumberText;
    public int levelIndex;

    public void OnClickSelectLevelButton()
    {
        int newIndex = levelIndex + 1;
        //PlayerPrefs.SetInt("LevelIndex",newIndex );
        SceneManager.LoadScene(1);
    }

}
