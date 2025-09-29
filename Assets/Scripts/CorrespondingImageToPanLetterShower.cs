using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CorrespondingImageToPanLetterShower : MonoBehaviour
{
   
    public Image letterChildImage;
    public Text panLetterText;
    public Sprite[] panLetterImages;
    public GameObject selectingIamge;

    public Sprite CurrentSprite { get; private set; }

    private void OnEnable()
    {
        LineDrawer.OnLineConnect += LineDrawer_OnLineConnect;
    }

    private void OnDisable()
    {
        LineDrawer.OnLineConnect -= LineDrawer_OnLineConnect;
    }

    private void LineDrawer_OnLineConnect()
    {
       // selectingIamge.SetActive(true);
    }


    private void Update()
    {

        if (!string.IsNullOrEmpty(panLetterText.text))
        {
            char c = panLetterText.text.ToUpper()[0];
            int index = c - 'A'; // A=0, B=1, ... Z=25

            if (index >= 0 && index < panLetterImages.Length)
            {
                CurrentSprite = panLetterImages[index];
                letterChildImage.sprite = CurrentSprite;
                panLetterText.color = Color.clear;
            }
        }



        #region OLD text to Letter

       /* if (panLetterText.text == "A")
        {
            letterChildImage.sprite = panLetterImages[0];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "B")
        {
            letterChildImage.sprite = panLetterImages[1];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "C")
        {
            letterChildImage.sprite = panLetterImages[2];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "D")
        {
            letterChildImage.sprite = panLetterImages[3];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "E")
        {
            letterChildImage.sprite = panLetterImages[4];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "F")
        {
            letterChildImage.sprite = panLetterImages[5];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "G")
        {
            letterChildImage.sprite = panLetterImages[6];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "H")
        {
            letterChildImage.sprite = panLetterImages[7];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "I")
        {
            letterChildImage.sprite = panLetterImages[8];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "J")
        {
            letterChildImage.sprite = panLetterImages[9];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "K")
        {
            letterChildImage.sprite = panLetterImages[10];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "L")
        {
            letterChildImage.sprite = panLetterImages[11];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "M")
        {
            letterChildImage.sprite = panLetterImages[12];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "N")
        {
            letterChildImage.sprite = panLetterImages[13];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "O")
        {
            letterChildImage.sprite = panLetterImages[14];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "P")
        {
            letterChildImage.sprite = panLetterImages[15];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "Q")
        {
            letterChildImage.sprite = panLetterImages[16];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "R")
        {
            letterChildImage.sprite = panLetterImages[17];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "S")
        {
            letterChildImage.sprite = panLetterImages[18];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "T")
        {
            letterChildImage.sprite = panLetterImages[19];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "U")
        {
            letterChildImage.sprite = panLetterImages[20];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "V")
        {
            letterChildImage.sprite = panLetterImages[21];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "W")
        {
            letterChildImage.sprite = panLetterImages[22];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "X")
        {
            letterChildImage.sprite = panLetterImages[23];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "Y")
        {
            letterChildImage.sprite = panLetterImages[24];
            panLetterText.color = Color.clear;
        }
        else if (panLetterText.text == "Z")
        {
            letterChildImage.sprite = panLetterImages[25];
            panLetterText.color = Color.clear;
        }
        else
        {
            Debug.Log("Empty");
        }*/

        #endregion OLD text to Letter
    }
}


