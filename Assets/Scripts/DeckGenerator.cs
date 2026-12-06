using System.Collections.Generic;
using UnityEngine;

public class DeckGenerator : MonoBehaviour
{
    public static DeckGenerator instance { get; private set; }
    public List<CardSO> cardsSO = new List<CardSO>();
    public List<Suit> suits = new List<Suit>();
    public List<Card> spawnedCards = new List<Card>();

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        GSManager.OnGameStart += Generate;

    }

    void Generate()
    {
        for (int i = 0; i < cardsSO.Count; i++)
        {
            if (cardsSO[i] == null) return;


            for (int x = 0; x < suits.Count; x++)
            {

                Card card = new Card();
                card.simbol = cardsSO[i].simbol;
                card.value = cardsSO[i].value;
                card.suit = suits[x];

                spawnedCards.Add(card);

            }
        }


    }


}
