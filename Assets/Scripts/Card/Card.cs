using UnityEngine;

[System.Serializable]
public class Card
{
    public string simbol;
    public int value;
    public Suit suit;
    public int[] suitPositions = new int[11];
}


