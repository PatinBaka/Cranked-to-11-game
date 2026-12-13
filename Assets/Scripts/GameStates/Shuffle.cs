using System.Collections.Generic;
using UnityEngine;

public class Shuffle : GameState
{
    public Shuffle(GameManager gm) : base(gm) { }
    List<CardView> deck = new List<CardView>();
    private System.Random rng;

    public override void Enter()
    {
        AudioClip clip = gm.rules.audioData.shuffle[Random.Range(0, gm.rules.audioData.shuffle.Length)];
        SFXManager.instance.PlaySound(clip, 1f);
        deck = ShuffleCards(DeckGenerator.instance.GetDeck());

        gm.ChangeState(new WaitForPlay(gm));

    }

    public override void Exit()
    {
        HandManager.instance.SetDeck(deck);

    }

    List<CardView> ShuffleCards(List<CardView> cards)
    {
        rng = new System.Random(Random.Range(0, 10000));

        int x = rng.Next(0, cards.Count);

        for (int i = 0; i < cards.Count; i++)
        {
            var y = cards[i];
            cards[i] = cards[x];
            cards[x] = y;

            x = rng.Next(0, cards.Count);
        }

        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].Override(i);
        }
        return cards;
    }

}
