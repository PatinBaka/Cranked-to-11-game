using UnityEngine;

[CreateAssetMenu(fileName = "SuitMultSkill", menuName = "Upgrades / Skills / SuitMultSkill")]
public class SuitMultSkill : UpgSkill
{
    public override void DoUpgrade(UpgradeView view, PlayerData plData)
    {
        SuitName suit = view.upgrade.suitN;
        switch (suit)
        {
            case SuitName.Clubs:
                plData.clubsMulti += view.value;
                break;
            case SuitName.Hearts:
                plData.heartsMulti += view.value;
                break;
            case SuitName.Spades:
                plData.spadesMulti += view.value;
                break;
            case SuitName.Diamonds:
                plData.diamondsMulti += view.value;
                break;
            case SuitName.All:
                plData.clubsMulti += view.value;
                plData.heartsMulti += view.value;
                plData.spadesMulti += view.value;
                plData.diamondsMulti += view.value;
                break;
        }

    }

}
