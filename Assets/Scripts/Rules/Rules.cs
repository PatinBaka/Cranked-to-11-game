using UnityEngine;

[CreateAssetMenu(fileName = "Rules", menuName = "Cards / Rules")]
public class Rules : ScriptableObject
{
    public int maxCardsGet = 4;
    public int minCardsGet = 1;
    public int startMult = 1;
    public float startMoney = 0;

}
