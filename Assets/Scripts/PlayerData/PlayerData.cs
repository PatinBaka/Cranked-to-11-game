using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newPlayerData", menuName = "Cards / PlayerData")]
public class PlayerData : ScriptableObject
{
    public float multiplier = 1;
    public float tokens = 20;
    public Dictionary<Suit, float> SuitMults = new Dictionary<Suit, float>();


}
