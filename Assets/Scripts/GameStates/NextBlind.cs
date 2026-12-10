using UnityEngine;

public class NextBlind : GameState
{
    public NextBlind(GameManager gm) : base(gm) { }


    public override void Enter()
    {
        GameManager.instance.ChangeState(new StartBlind(gm));

    }
    public override void Update()
    {


    }

    public override void Exit()
    {

    }

}
