using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Dealing : GameState
{
    public Dealing(GameManager gm, int diceNumb) : base(gm)
    {
        deck = HandManager.instance.GetDeck();
        cardsInHand = HandManager.instance.GetHand();

        d = diceNumb + cardsInHand.Count;
    }
    List<CardView> deck = new List<CardView>();
    List<CardView> cardsInHand = new List<CardView>();
    List<CardView> movingOnes = new List<CardView>();
    List<CardView> stoppedOnes = new List<CardView>();
    List<Vector2> positions = new List<Vector2>();

    private System.Random rng;
    int d;
    bool stoped;

    public override void Enter()
    {

        rng = new System.Random(Random.Range(0, 100));
        positions = HandManager.instance.GetPositions(d - cardsInHand.Count);
        HashSet<CardView> handSet = cardsInHand.ToHashSet();

        while (handSet.Count < d)
        {
            int index = rng.Next(0, deck.Count);
            handSet.Add(deck[index]);

            movingOnes.Add(deck[index]);
            Debug.Log("card added: " + deck[index].card.simbol + " de " + deck[index].card.suit.SuitName);

        }
        cardsInHand = handSet.ToList();

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            cardsInHand[i].Override(i);

        }

        Debug.Log("cards in hand: " + cardsInHand.Count);

    }
    public override void Update() { }
    public override void FixedUpdate()
    {
        if (stoppedOnes.Count < movingOnes.Count)
        {

            for (int i = 0; i < movingOnes.Count; i++)
            {
                if (!stoppedOnes.Contains(movingOnes[i]))
                    if (!movingOnes[i].Move(positions[i]))
                        stoppedOnes.Add(movingOnes[i]);


            }
        }
        else if (!stoped)
        {
            stoped = true;
            GameManager.instance.ChangeState(new WaitForPlay(gm));
        }
    }
    public override void Exit()
    {
        HandManager.instance.SetHand(cardsInHand.ToList());


    }



}
