using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName ="PlayerData", menuName = "HeathData/PlayerData")]
public class PlayerData : ScriptableObject
{
    public string PlayerName;
    public int PlayerId;
}
