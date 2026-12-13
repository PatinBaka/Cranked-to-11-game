using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Rules", menuName = "Cards / Rules")]
public class Rules : ScriptableObject
{
    [Header("Values")]
    public int NumbMax = 35;
    public int NumbMin = 21;
    public int CardsPlay = 4;
    public int Discards = 3;
    public int startMult = 1;
    [Header("Sprites")]
    public Sprite niquelIcon;
    [Header("Card Lists")]
    public Suit[] suits;
    public CardSO[] cardsSO;
    [Header("Datas")]
    public PlayerData startPlayerData;
    public AudioData audioData;
    [Header("Game Lists")]
    public Blind[] blinds;
    public Rarity[] rarities;
    public Upgrade[] upgrades;


}
