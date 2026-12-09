using UnityEngine;

public class WaitForPlay : GameState
{
    public WaitForPlay(GameManager gm) : base(gm) { }


    public override void Enter()
    {
        if (BlindManager.instance.CanPlayHand())
            gm.EnablePlay(true);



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
