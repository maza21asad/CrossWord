using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[System.Serializable]
public class CellData
{
    public int wordIndex;
    public int x;
    public int y;
    public string letter;
}

[System.Serializable]
public class LevelJson
{
    public int id;
    public string letters;
    public List<string> solutionWords;
    public int gridWidth;
    public int gridHeight;
    public List<CellData> cells;
}


[CreateAssetMenu(fileName = "ScriptableObject", menuName = "ScriptableObject/CrossWordRegion")]
public class CrossWordRegionBg : ScriptableObject
{
    public int id;
    public string letters;
    public List<string> solutionWords;
    public int gridWidth;
    public int gridHeight;
    public List<CellData> cells;
}

