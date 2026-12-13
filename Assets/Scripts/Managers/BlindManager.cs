using System;
using UnityEngine;

public class BlindManager : MonoBehaviour
{
    public static BlindManager instance { get; private set; }
    public Rules rules;
    Blind selectedBlind;
    int handsPlayed;
    int discardsPlayed;
    int round;
    int maxRounds;
    float target;

    void Awake()
    {
        instance = this;
    }

    public Blind SetUpBlind()
    {

        handsPlayed = 0;
        discardsPlayed = 0;
        round = 1;
        maxRounds = rules.blinds.Length;
        selectedBlind = rules.blinds[round - 1];
        target = selectedBlind.target;

        GameManager.instance.BlindStarted();

        return selectedBlind;
    }
    public Blind NextBlind()
    {
        round++;
        if (round > maxRounds)
        {
            GameManager.instance.ChangeState(new Win(GameManager.instance));
            return null;
        }
        handsPlayed = 0;
        discardsPlayed = 0;
        selectedBlind = rules.blinds[round - 1];
        target = selectedBlind.target;

        GameManager.instance.BlindStarted();

        return selectedBlind;
    }

    public bool AddPlayHand()
    {
        if (handsPlayed >= rules.CardsPlay) return false;

        handsPlayed++;
        return true;
    }
    public bool AddDiscard()
    {
        if (discardsPlayed >= rules.Discards) return false;

        discardsPlayed++;
        return true;
    }
    public bool CanPlayHand()
    {
        if (handsPlayed >= rules.CardsPlay) return false;

        return true;
    }
    public bool CanDiscard()
    {
        if (discardsPlayed >= rules.Discards) return false;

        return true;
    }

    public string GetHandsLeft()
    {
        return rules.CardsPlay - handsPlayed + "";
    }
    public int GetHandsLeftNumb()
    {
        return rules.CardsPlay - handsPlayed;
    }
    public string GetDiscardsLeft()
    {
        return rules.Discards - discardsPlayed + "";
    }

    public string IndexOfBlind(Blind blind)
    {
        return Array.IndexOf(rules.blinds, blind) + 1 + "/" + rules.blinds.Length;

    }

    public int GetTarget() { return (int)target; }
    public Blind GetBlind() { return selectedBlind; }

}
