using TMPro;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    public static PointManager instance { get; private set; }
    public float currPoints;
    public float tokens;
    public float multi;


    public Rules rules;

    #region set
    void Awake()
    {
        instance = this;

    }
    void OnEnable()
    {
        GameManager.OnGameStart += StartGame;
    }
    void OnDisable()
    {
        GameManager.OnGameStart -= StartGame;
    }
    #endregion set


    public void StartGame()
    {
        currPoints = 0;

        tokens = rules.playterData.tokens;

        multi = rules.playterData.multiplier;
    }


    public bool TargetAchieved()
    {
        if (currPoints < BlindManager.instance.GetTarget())
            return false;
        else
            return true;


    }


}
