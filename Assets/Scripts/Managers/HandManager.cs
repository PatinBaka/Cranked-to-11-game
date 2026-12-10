using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    public static HandManager instance { get; private set; }
    private List<CardView> hand = new List<CardView>();
    private List<CardView> deckOfCards = new List<CardView>();
    [SerializeField] private Transform HandT;
    float space = 1f;


    void Awake()
    {
        instance = this;
    }


    public List<Vector2> GetPositions(int amount)
    {
        List<Vector2> newPositions = new List<Vector2>();

        for (int i = 0; i < amount; i++)
        {
            Vector2 pos = new Vector2(HandT.position.x + (space * (i + hand.Count)), HandT.position.y);
            newPositions.Add(pos);

        }

        return newPositions;

    }

    public void SetHand(List<CardView> cards)
    {
        hand = cards;
        deckOfCards.RemoveAll(c => hand.Contains(c));
    }
    public void AddToHand(List<CardView> cards)
    {
        for (int i = 0; i < cards.Count; i++)
        {
            hand.Add(cards[i]);

        }


    }


    public void SetDeck(List<CardView> shuffledDeck)
    {
        deckOfCards = shuffledDeck;


    }

    public List<CardView> GetDeck()
    {
        return deckOfCards;
    }

    public List<CardView> GetHand()
    {
        return hand;
    }

    public void PlayHand()
    {
        if (hand.Count <= 0) return;
        GameManager.instance.ChangeState(new PlayHand(GameManager.instance, new List<CardView>(hand)));
        hand.Clear();
    }
    public void DiscardyHand()
    {
        if (hand.Count <= 0) return;
        GameManager.instance.ChangeState(new Discard(GameManager.instance, new List<CardView>(hand)));
        hand.Clear();
    }

}
