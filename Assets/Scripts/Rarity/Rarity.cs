using UnityEngine;

[CreateAssetMenu(fileName = "newRarity", menuName = "Upgrades / Rarity")]
public class Rarity : ScriptableObject
{
    public string Name;
    [ColorUsage(true, true)]
    public Color color;
    [Range(0, 150)]
    public int percent;

}
