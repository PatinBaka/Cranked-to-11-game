using System.Collections.Generic;
using UnityEngine;

public class VerifyPoints : GameState
{
    public VerifyPoints(GameManager gm, List<CardView> playedCards) : base(gm)
    {
        cardViews = playedCards;

        for (int i = 0; i < cardViews.Count; i++)
            cards.Add(cardViews[i].card);

    }

    List<CardView> cardViews;
    List<Card> cards;
    float percent;
    float points;
    int x = 21;
    public override void Enter()
    {
        int somate = 0;
        for (int i = 0; i < cards.Count; i++)
        {
            somate += cards[i].value;

        }


        if (somate <= x)
            percent = somate / x * 10;
        else
            percent = (2 * x - somate) / 21;

        points = gm.rules.playterData.multiplier * gm.rules.playterData.pointBase * percent;

    }
    public override void Update()
    {

    }
    public override void Exit()
    {


    }
}
