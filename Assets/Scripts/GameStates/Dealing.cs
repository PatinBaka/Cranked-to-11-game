using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Dealing : GameState
{
    public Dealing(GameManager gm, int diceNumb) : base(gm)
    {
        deck = HandManager.instance.GetDeck();
        cardsInHand = HandManager.instance.GetHand();

        d = diceNumb;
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

        HashSet<CardView> handSet = cardsInHand.ToHashSet();
        deck.RemoveAll(c => cardsInHand.Contains(c));
        d = Mathf.Min(d, deck.Count);
        positions = HandManager.instance.GetPositions(d);

        for (int i = 0; i < d; i++)
        {
            int index = rng.Next(0, deck.Count);
            handSet.Add(deck[index]);
            movingOnes.Add(deck[index]);

            deck.RemoveAt(index);

        }
        cardsInHand = handSet.ToList();

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            cardsInHand[i].Override(i);

        }

        Debug.Log("cards in hand: " + cardsInHand.Count);

        AudioClip clip = gm.rules.audioData.deal[Random.Range(0, gm.rules.audioData.deal.Length)];
        for (int i = 0; i < cardsInHand.Count; i++)
            SFXManager.instance.PlaySound(0.05f * i, clip, 1f);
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
