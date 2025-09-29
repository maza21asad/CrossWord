using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextPreveiwerNew : MonoBehaviour
{
    public static TextPreveiwerNew instance;

    [Header("UI Setup")]
    public Transform previewParent;
    public GameObject letterPrefab;

    private GameObject last;

    private List<GameObject> spawnedLetters = new List<GameObject>();


    private void Awake()
    {
        instance = this;

    }

    
    public void AddPreviewLetter(Sprite letterSprite)
    {
        GameObject clone = Instantiate(letterPrefab, previewParent);
        clone.transform.GetChild(1).GetComponent<Image>().sprite = letterSprite;
        spawnedLetters.Add(clone);
    }

   
    public void RemoveLastPreviewLetter()
    {
        if (spawnedLetters.Count > 0)
        {
            last = spawnedLetters[spawnedLetters.Count - 1];
            spawnedLetters.RemoveAt(spawnedLetters.Count - 1);
            Destroy(last);
        }
    }

   
    public void ClearPreview()
    {
        foreach (var obj in spawnedLetters)
        {
            Destroy(obj);
        }
        spawnedLetters.Clear();
    }
}
