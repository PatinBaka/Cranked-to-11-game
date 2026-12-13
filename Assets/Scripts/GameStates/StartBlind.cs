
using UnityEngine;

public class StartBlind : GameState
{
    public StartBlind(GameManager gm) : base(gm) { }

    float duration = 6f;
    public override void Enter()
    {
        Blind blind = BlindManager.instance.SetUpBlind();
        string name = blind.BlindName;
        Sprite sprite = blind.icon;
        TransitionScreen.instance.StartTransition
        (name, sprite, duration, () => gm.ChangeState(new Shuffle(gm)));

    }
    public override void Update()
    {


    }

    public override void Exit()
    {

    }


}
