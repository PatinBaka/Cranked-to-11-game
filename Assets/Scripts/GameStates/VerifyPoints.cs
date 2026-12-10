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
    List<Card> cards = new List<Card>();
    float percent;
    float points;
    int x = 21;
    public override void Enter()
    {
        int somate = 0;
        float mult = gm.rules.playterData.multiplier;
        float tokens = gm.rules.playterData.tokens;

        for (int i = 0; i < cards.Count; i++)
        {
            somate += cards[i].value;
            mult += cards[i].suit.multi;

        }


        if (somate <= x)
            percent = (float)somate / x * 10;
        else
            percent = (float)(2 * x - somate) / 21;

        points = Mathf.RoundToInt(mult * tokens * percent);

        PointManager.instance.SetPlay(points, mult, tokens);

        Debug.Log("Points achieved " + points);

        bool achieved = PointManager.instance.TargetAchieved();
        bool canPlay = BlindManager.instance.CanPlayHand();

        if (achieved || !canPlay && achieved)

            gm.ChangeState(new FinishBlind(gm, achieved));

        else if (canPlay)
            gm.ChangeState(new WaitForPlay(gm));
        else if (!canPlay && !achieved)
            gm.ChangeState(new FinishBlind(gm, achieved));



    }
    public override void Update()
    {

    }
    public override void Exit()
    {
        PointManager.instance.UnsetPlay();

    }
}
