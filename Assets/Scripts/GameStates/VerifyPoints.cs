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
    float duration = 3f;
    float currTime;
    bool canUpdate;
    bool hided;
    bool ended;
    SFXManager sfx;
    AudioData data;
    DelayManager delayer;

    public override void Enter()
    {
        sfx = SFXManager.instance;
        delayer = DelayManager.instance;
        data = gm.rules.audioData;
        x = PointManager.instance.Numb;
        if (x <= 0) Debug.LogWarning("X é 0 ou menos!!");

        int somate = 0;
        float mult = gm.playerData.multiplier;
        float tokens = gm.playerData.tokens;


        for (int i = 0; i < cards.Count; i++)
        {
            somate += cards[i].value;
            mult += GameManager.instance.playerData.SuitMults[cards[i].suit];

        }

        int diff = Mathf.Abs(somate - x);

        if (diff > tolerance)
        {
            if (somate <= x)
                percent = (float)somate / x / 2;
            else
                percent = (float)(2 * x - somate) / x / 2;
        }
        else if (somate <= x)
            percent = (float)somate / x;
        else
            percent = (float)(2 * x - somate) / x;

        percent = Mathf.Max(0, percent);
        points += Mathf.Round(mult * tokens * percent * gm.playerData.basePercent / 100f);

        Vector2 basePos = PlayManager.instance.selectedPlay.boxPosition.position;
        Vector2 pos = new Vector2(basePos.x, basePos.y + 4);


        gm.CriarValueBox(null, Mathf.RoundToInt(percent * 100) + "%", pos);
        sfx.PlaySound(data.points[Random.Range(0, data.points.Length)], 1f);
        delayer.Delay(2f, () => SetMultAfter(mult, tokens, gm.playerData.basePercent));

        foreach (CardView card in cardViews)
        {
            card.TurnFace(true);

        }

    }
    public override void Update()
    {
        if (!canUpdate) return;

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

            PlayManager.instance.VerifyPlays();
            if (achieved || !canPlay)
            {
                gm.ChangeState(new FinishBlind(gm, achieved));
            }
            else
            {
                gm.ChangeState(new WaitForPlay(gm));
            }


        }

    }
    public override void Exit()
    {
        HudManager.instance.UnsetPlay();

    }

    void SetMultAfter(float mult, float tokens, float percentMade)
    {
        AudioClip clip = data.niquel[Random.Range(0, data.niquel.Length)];
        for (int i = 0; i < 4; i++)
            sfx.PlaySound(0 + (float)i / 5, clip, 1f);
        bool fire = percentMade >= 110;
        HudManager.instance.SetPlay(points, mult, tokens, percentMade, fire);
        Vector2 toWorld = Camera.main.ScreenToWorldPoint(HudManager.instance.pointsText.transform.position);
        Vector2 pos = new Vector2(toWorld.x + 2, toWorld.y);
        gm.CriarValueBox(gm.rules.niquelIcon, "+" + points, pos);
        canUpdate = true;
    }
}
