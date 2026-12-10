using UnityEngine;

public class BlindManager : MonoBehaviour
{
    public static BlindManager instance { get; private set; }
    public Rules rules;
    Blind selectedBlind;
    int handsPlayed;
    int round;
    int maxRounds;
    float target;

    void Awake()
    {
        instance = this;
    }

    public string SetUpBlind()
    {

        handsPlayed = 0;
        round = 1;
        maxRounds = rules.blinds.Length;
        selectedBlind = rules.blinds[round - 1];
        target = selectedBlind.target;

        return selectedBlind.BlindName;
    }

    public bool AddPlayHand()
    {
        if (handsPlayed >= rules.maxPlayHands) return false;

        handsPlayed++;
        return true;
    }
    public bool CanPlayHand()
    {
        if (handsPlayed >= rules.maxPlayHands) return false;

        return true;
    }

    public int GetTarget()
    {

        return (int)target;
    }

}
