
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
        Blind blind = BlindManager.instance.NextBlind();
        string name = blind.BlindName;
        Sprite sprite = blind.icon;

        if (name == null) return;

        gm.playerData.basePercent += (float)2 * BlindManager.instance.GetHandsLeftNumb();
        TransitionScreen.instance.StartTransition(
            name, sprite, duration, fadeIn, () => gm.ChangeState(new OpenShop(gm)));


    }
    public override void Update()
    {


    }

    public override void Exit()
    {

    }


}
