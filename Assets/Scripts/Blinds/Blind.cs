using UnityEngine;

[CreateAssetMenu(fileName = "newBlind", menuName = "Cards / Blind")]
public class Blind : ScriptableObject
{
    public string BlindName = "New Blind";
    public Sprite icon;
    [Range(1, 50000)]
    public int target;



}
