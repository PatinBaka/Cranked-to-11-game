using UnityEngine;

public class WaitForPlay : GameState
{
    public WaitForPlay(GameManager gm) : base(gm) { }


    public override void Enter()
    {
        gm.EnablePlay(true);

    }
    public override void Update()
    {

    }
    public override void Exit()
    {
        gm.EnablePlay(false);

    }

}
