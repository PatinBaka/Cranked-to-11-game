using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Rules", menuName = "Cards / Rules")]
public class Rules : ScriptableObject
{
    public int maxCardsGet = 4;
    public int minCardsGet = 1;
    public int startMult = 1;
    public float startMoney = 0;
    public int maxPlays = 10;
    public int maxPlayHands = 4;
    public Suit[] suits;
    public CardSO[] cardsSO;
    public PlayerData startPlayerData;
    public PlayerData playterData;
    public Blind[] blinds;

}
