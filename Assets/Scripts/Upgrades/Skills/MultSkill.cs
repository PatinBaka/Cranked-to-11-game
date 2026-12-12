using UnityEngine;

[CreateAssetMenu(fileName = "MultSkill", menuName = "Upgrades / Skills / MultSkill")]
public class MultSkill : UpgSkill
{
    public override void DoUpgrade(UpgradeView view, PlayerData plData)
    {
        plData.multiplier += view.value;

    }
}
