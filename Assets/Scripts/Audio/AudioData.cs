using UnityEngine;


[CreateAssetMenu(fileName = "ClipsData", menuName = "AudioD / AudioData")]
public class AudioData : ScriptableObject
{

    public AudioClip[] shuffle, deal;


    public AudioClip[] click, clickGame, open;


    public AudioClip[] niquel, mult, points;

    public AudioClip[] dice;
    public AudioClip[] diceHit;
    public AudioClip[] diceEnd;

    public AudioClip[] nextBlind;
}
