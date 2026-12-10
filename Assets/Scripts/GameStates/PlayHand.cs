using System.Collections.Generic;
using UnityEngine;

public class PlayHand : GameState
{
    public PlayHand(GameManager gm, List<CardView> playedCards) : base(gm)
    {
        cards = playedCards;
    }

    List<CardView> cards;
    List<CardView> movingOnes = new List<CardView>();
    List<CardView> stoppedOnes = new List<CardView>();
    List<Vector2> positions = new List<Vector2>();

    bool stoped;

    public override void Enter()
    {
        if (!BlindManager.instance.AddPlayHand()) Debug.Log("acabou as jogadas");
        positions = PlayManager.instance.selectedPlay.SendCards(cards);
        movingOnes = cards;

    }
    public override void Update()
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
            GameManager.instance.ChangeState(new VerifyPoints(gm, cards));
        }
    }
    public override void Exit()
    {


    }

}
