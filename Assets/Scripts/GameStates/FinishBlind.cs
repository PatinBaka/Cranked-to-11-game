
using UnityEngine;

public class FinishBlind : GameState
{
    public FinishBlind(GameManager gm) : base(gm) { }

    float duration = 6f;
    public override void Enter()
    {
        TransitionScreen.instance.StartTransition
        (BlindManager.instance.SetUpBlind(), duration, () => gm.ChangeState(new Shuffle(gm)));

    }
    public override void Update()
    {


    }

    public override void Exit()
    {

    }


}
