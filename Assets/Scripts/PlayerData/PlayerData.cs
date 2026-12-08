using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newPlayerData", menuName = "Cards / PlayerData")]
public class PlayerData : ScriptableObject
{
    public float multiplier = 1;
    public float pointBase = 20;
    public float clubsMulti = 1,
                heartsMulti = 1,
                spadesMulti = 1,
                diamondsMulti = 1;


}
