using UnityEngine;

[CreateAssetMenu(fileName = "TokenSkill", menuName = "Upgrades / Skills / TokenSkill")]
public class TokenSkill : UpgSkill
{
    public override void DoUpgrade(UpgradeView view, PlayerData plData)
    {
        plData.tokens += view.value;


    }

}
