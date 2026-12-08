using UnityEngine;

public class WaitForPlay : GameState
{
    public WaitForPlay(GameManager gm) : base(gm) { }


    public override void Enter()
    {
        Debug.Log("waiting for play");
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
