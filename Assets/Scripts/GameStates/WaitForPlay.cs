using UnityEngine;

public class WaitForPlay : GameState
{
    public WaitForPlay(GameManager gm) : base(gm) { }


    public override void Enter()
    {
        if (HandManager.instance.GetDeck().Count == 0)
        {
            GameManager.instance.ChangeState(new Shuffle(gm));
        }
        else
        {
            bool play = BlindManager.instance.CanPlayHand();
            gm.EnablePlay(play);
            gm.EnableDiscard(BlindManager.instance.CanDiscard());
            DiceManager.instance.notWaiting = play;
        }



    }
    public override void Update()
    {

    }
    public override void Exit()
    {
        gm.EnablePlay(false);
        gm.EnableDiscard(false);

    }

}
