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
    int x;
    int tolerance = 7;
    float duration = 6f;
    float currTime;
    bool hided;
    bool ended;

    public override void Enter()
    {
        x = gm.rules.Numb;

        int somate = 0;
        float mult = gm.rules.playterData.multiplier;
        float tokens = gm.rules.playterData.tokens;

        for (int i = 0; i < cards.Count; i++)
        {
            somate += cards[i].value;
            mult += cards[i].suit.multi;

        }

        int diff = Mathf.Abs(somate - x);

        if (diff > tolerance)
            percent = (float)somate / x;
        else if (somate <= x)
            percent = (float)somate / x;
        else
            percent = (float)(2 * x - somate) / x;


        Vector2 pos = PlayManager.instance.selectedPlay.boxPosition.position;
        gm.CriarValueBox(null, Mathf.RoundToInt(percent * 100) + "", pos);

        points += Mathf.Round(mult * tokens * percent);

        HudManager.instance.SetPlay(points, mult, tokens);
        Vector2 toWorld = Camera.main.ScreenToWorldPoint(HudManager.instance.pointsText.transform.position);
        pos = new Vector2(toWorld.x + 2, toWorld.y);
        gm.CriarValueBox(gm.rules.niquelIcon, "+" + points, pos);

        Debug.Log("Points achieved " + points);


        foreach (CardView card in cardViews)
        {
            card.TurnFace(true);

        }

    }
    public override void Update()
    {
        if (currTime < duration)
        {
            currTime += Time.deltaTime;

        }
        else if (!hided)
        {
            hided = true;

            foreach (CardView card in cardViews)
            {
                card.TurnFace(false);

            }
        }
        else if (!ended)
        {
            ended = true;
            bool achieved = PointManager.instance.TargetAchieved();
            bool canPlay = BlindManager.instance.CanPlayHand();

            if (achieved || !canPlay && achieved)
            {
                PlayManager.instance.VerifyPlays();
                gm.ChangeState(new FinishBlind(gm, achieved));
            }
            else if (canPlay)
            {
                PlayManager.instance.VerifyPlays();
                gm.ChangeState(new WaitForPlay(gm));
            }
            else if (!canPlay && !achieved)
            {
                gm.ChangeState(new FinishBlind(gm, achieved));
            }

        }

    }
    public override void Exit()
    {
        HudManager.instance.UnsetPlay();

    }

}
