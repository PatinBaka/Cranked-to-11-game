using UnityEngine;

[CreateAssetMenu(fileName = "newSuit", menuName = "Cards / Suit")]
public class Suit : ScriptableObject
{
    public string SuitName;
    public float multi;
    public Sprite sprite; 
    [ColorUsage(true, true)]
    public Color color;


}
