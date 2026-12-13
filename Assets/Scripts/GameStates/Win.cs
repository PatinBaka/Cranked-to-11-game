using UnityEngine;

public class Win : GameState
{
    public Win(GameManager gm) : base(gm) { }

    public override void Enter()
    {
        WinManager.instance.SetPanel(true);

    }
    public override void Update()
    {


    }
    public override void Exit()
    {
        WinManager.instance.SetPanel(false);

    }

}
