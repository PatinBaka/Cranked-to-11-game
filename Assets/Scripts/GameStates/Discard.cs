using System.Collections.Generic;
using UnityEngine;

public class Discard : GameState
{
    public Discard(GameManager gm, List<CardView> discartedCards) : base(gm)
    {
        cards = discartedCards;
    }

    List<CardView> cards;
    List<CardView> movingOnes = new List<CardView>();
    List<CardView> stoppedOnes = new List<CardView>();
    Vector2 position;
    bool stoped;
   


    public override void Enter()
    {

        DiscardManager.instance.Discard(cards, true);
        position = DiscardManager.instance.transform.position;
        movingOnes = cards;
        HudManager.instance.SetPlay(0, 0, 0);
    }
    public override void Update()
    {
        if (stoppedOnes.Count < movingOnes.Count)
        {

            for (int i = 0; i < movingOnes.Count; i++)
            {
                if (!stoppedOnes.Contains(movingOnes[i]))
                    if (!movingOnes[i].Move(position))
                        stoppedOnes.Add(movingOnes[i]);


            }
        }
        else if (!stoped)
        {
            stoped = true;
            if (HandManager.instance.GetDeck().Count == 0)
                GameManager.instance.ChangeState(new Shuffle(gm));
            else
                GameManager.instance.ChangeState(new WaitForPlay(gm));

        }
    }
    public override void Exit()
    {
        HudManager.instance.UnsetPlay();

    }


}
