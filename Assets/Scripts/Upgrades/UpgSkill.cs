using UnityEngine;


public abstract class UpgSkill : ScriptableObject
{
    public abstract void DoUpgrade(UpgradeView view, PlayerData plData);


}
