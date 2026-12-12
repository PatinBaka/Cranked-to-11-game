
using UnityEngine;

public class FinishBlind : GameState
{
    public FinishBlind(GameManager gm, bool didAchieved) : base(gm)
    {
        achieved = didAchieved;
    }

    bool achieved;
    float duration = 3f;
    float fadeIn = 0.6f;

    public override void Enter()
    {
        if (!achieved)
        {
            gm.ChangeState(new Lose(gm));
            return;
        }
        string name = BlindManager.instance.NextBlind();

        if (name == null) return;
        TransitionScreen.instance.StartTransition(
            name, duration, fadeIn, () => gm.ChangeState(new OpenShop(gm)));


    }
    public override void Update()
    {


    }

    public override void Exit()
    {

    }


}
