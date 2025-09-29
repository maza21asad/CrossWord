using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GridController : MonoBehaviour
{
    [SerializeField] private RectTransform gridRoot;   // Parent with GridLayoutGroup
    [SerializeField] private GameObject cellPrefab;    // UI prefab for cell

    private Dictionary<(int, int), TMP_Text> cellMap = new(); // coordinate → text

    public void Build(CrossWordRegionBg level)
    {
        // Clear previous
        foreach (Transform c in gridRoot) Destroy(c.gameObject);
        cellMap.Clear();

        // Setup grid size
        GridLayoutGroup layout = gridRoot.GetComponent<GridLayoutGroup>();
        if (layout != null)
        {
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = level.gridWidth;
        }

       
        for (int y = 0; y < level.gridHeight; y++)
        {
            for (int x = 0; x < level.gridWidth; x++)
            {
                var cell = Instantiate(cellPrefab, gridRoot);
                TMP_Text txt = cell.GetComponentInChildren<TMP_Text>();
                txt.text = ""; 
                cellMap[(x, y)] = txt;
            }
        }

       
        foreach (var c in level.cells)
        {
            if (cellMap.TryGetValue((c.x, c.y), out TMP_Text txt))
            {
                txt.text = "_"; 
                txt.color = Color.black;
            }
        }
    }

    public void GenerateCrossWordAnswerBG(CrossWordRegionBg level)
    {
        for (int y = 0; y < level.gridHeight; y++)
        {
            for (int x = 0; x < level.gridWidth; x++)
            {
                var cell = Instantiate(cellPrefab, gridRoot);
            }
        }
    }

    public void RevealWord(CrossWordRegionBg level, string word)
    {
        word = word.ToUpperInvariant();

        // go through each cell that belongs to this word
        foreach (var c in level.cells)
        {
            if (level.solutionWords[c.wordIndex].Equals(word, System.StringComparison.OrdinalIgnoreCase))
            {
                if (cellMap.TryGetValue((c.x, c.y), out TMP_Text txt))
                {
                    txt.text = c.letter; // show actual letter
                }
            }
        }
    }
}
