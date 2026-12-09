using UnityEngine;

[CreateAssetMenu(fileName = "newBlind", menuName = "Cards / Blind")]
public class Blind : ScriptableObject
{
    public string BlindName = "New Blind";
    [Range(1, 50000)]
    public int target;



}
