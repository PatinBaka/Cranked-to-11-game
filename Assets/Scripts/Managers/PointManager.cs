using TMPro;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    public static PointManager instance { get; private set; }
    public float currPoints;
    public float tokens;
    public float multi;
    public int Numb;

    public Rules rules;

    #region set
    void Awake()
    {
        instance = this;

    }
    void OnEnable()
    {
        GameManager.OnGameStart += StartGame;
        GameManager.OnBlindStart += BlindStarted;
    }
    void OnDisable()
    {
        GameManager.OnGameStart -= StartGame;
        GameManager.OnBlindStart -= BlindStarted;
    }
    #endregion set

    void BlindStarted(Blind newBlind)
    {
        Numb = Random.Range(rules.NumbMin, rules.NumbMax);
        currPoints = 0;
        HudManager.instance.UpdateBlind(newBlind);

    }

    public void StartGame()
    {
        currPoints = 0;

        tokens = GameManager.instance.playerData.tokens;

        multi = GameManager.instance.playerData.multiplier;
    }


    public bool TargetAchieved()
    {
        if (currPoints < BlindManager.instance.GetTarget())
            return false;
        else
            return true;


    }



}
