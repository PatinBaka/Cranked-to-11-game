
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

        int left = BlindManager.instance.GetHandsLeftNumb();
        Blind blind = BlindManager.instance.NextBlind();
        if (blind == null) return;
        string name = blind.BlindName;
        Sprite sprite = blind.icon;

        gm.playerData.basePercent += (float)2 * left;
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
