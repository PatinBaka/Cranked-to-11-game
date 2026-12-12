using UnityEngine;

public class OpenShop : GameState
{

    public OpenShop(GameManager gm) : base(gm) { }

    public override void Enter()
    {
        ShopManager.instance.SetPanel(true);

    }
    public override void Update()
    {


    }

    public override void Exit()
    {
        ShopManager.instance.SetPanel(false);
    }

}
