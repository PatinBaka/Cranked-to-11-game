using System.Collections.Generic;
using UnityEngine;

public class DeckGenerator : MonoBehaviour
{
    public static DeckGenerator instance { get; private set; }
    [Header("Card Lists")]

    public List<CardSO> cardsSO = new List<CardSO>();
    public List<Suit> suits = new List<Suit>();
    //private ones//
    private List<Card> createdCards = new List<Card>();
    private List<CardView> spawnedCards = new List<CardView>();
    [Header("Card Prefabs")]
    public CardView cardPrefab;

    [Header("SpawnPoints")]
    [SerializeField] private GameObject deckObj;


    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        GameManager.OnGameStart += Generate;

    }

    void Generate()
    {
        Clean();

        //Creating Cards
        for (int i = 0; i < cardsSO.Count; i++)
        {
            if (cardsSO[i] == null) continue;


            for (int x = 0; x < suits.Count; x++)
            {

                Card card = new Card();
                card.suitPositions = cardsSO[i].suitPositions;
                card.simbol = cardsSO[i].simbol;
                card.value = cardsSO[i].value;
                card.suit = suits[x];

                createdCards.Add(card);

            }
        }
        //Spawning Cards
        for (int i = 0; i < createdCards.Count; i++)
        {
            if (createdCards[i] == null) continue;

            CardView newCard = Instantiate(cardPrefab, deckObj.transform, deckObj.transform);
            newCard.transform.position = deckObj.transform.position;
            newCard.Override(i);
            newCard.SetCard(createdCards[i]);
            spawnedCards.Add(newCard);

        }


    }
    void Clean()
    {
        for (int i = 0; i < spawnedCards.Count; i++)
            Destroy(spawnedCards[i].gameObject);

        createdCards.Clear();
        spawnedCards.Clear();

    }

    public List<CardView> GetDeck()
    {

        return new List<CardView>(spawnedCards);

    }


}
