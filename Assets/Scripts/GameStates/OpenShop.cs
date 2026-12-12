using UnityEngine;

public class OpenShop : GameState
{

    public OpenShop(GameManager gm) : base(gm) { }

    public override void Enter()
    {
        ShopManager.instance.OpenShop();

    }
    public override void Update()
    {


    }

    public override void Exit()
    {
        ShopManager.instance.CloseShop();
    }

}
