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
            gm.EnablePlay(BlindManager.instance.CanPlayHand());
            gm.EnableDiscard(BlindManager.instance.CanDiscard());
        }



    }
    public override void Update()
    {

    }
    public override void Exit()
    {
        Debug.Log("stoping wait for play");
        gm.EnablePlay(false);

    }

}
