using UnityEngine;

public class Lose : GameState
{
    public Lose(GameManager gm) : base(gm) { }

    public override void Enter()
    {
        LoseManager.instance.SetPanel(true);

    }
    public override void Update()
    {


    }

    public override void Exit()
    {
        LoseManager.instance.SetPanel(false);
    }

}
