
using UnityEngine;

public class FinishBlind : GameState
{
    public FinishBlind(GameManager gm, bool didAchieved) : base(gm)
    {
        achieved = didAchieved;
    }

    bool achieved;
    float duration = 6f;
    public override void Enter()
    {
        

    }
    public override void Update()
    {


    }

    public override void Exit()
    {

    }


}
