
using UnityEngine;

[CreateAssetMenu(fileName = "newUpgrade", menuName = "Upgrades / Upgrade")]
public class Upgrade : ScriptableObject
{
    public string Name;
    public int value;
    public Sprite icon;
    public UpgSkill skill;
    public Suit suit;

}



