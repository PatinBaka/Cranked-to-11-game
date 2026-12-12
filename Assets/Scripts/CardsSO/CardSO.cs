using UnityEngine;

[CreateAssetMenu(fileName = "newCardSO", menuName = "Cards / CardSO")]
public class CardSO : ScriptableObject
{
    public string simbol;
    [Min(1)] public int value = 1;
    public int[] suitPositions;
}
