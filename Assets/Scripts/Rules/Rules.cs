using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Rules", menuName = "Cards / Rules")]
public class Rules : ScriptableObject
{
    public int Numb = 35;
    public int CardsPlay = 4;
    public int Discards = 3;
    public int startMult = 1;
    public Sprite niquelIcon;
    public Suit[] suits;
    public CardSO[] cardsSO;
    public PlayerData startPlayerData;
    public Blind[] blinds;
    public Rarity[] rarities;
    public Upgrade[] upgrades;


}
