using UnityEngine;

[CreateAssetMenu(fileName = "SuitMultSkill", menuName = "Upgrades / Skills / SuitMultSkill")]
public class SuitMultSkill : UpgSkill
{
    public override void DoUpgrade(UpgradeView view, PlayerData plData)
    {
        Suit suit = view.upgrade.suit;
        plData.SuitMults[suit] += view.value;


    }

}
