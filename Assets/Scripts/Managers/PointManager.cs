using TMPro;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    public static PointManager instance { get; private set; }
    float currPoints;
    float tokens;
    float multi;

    [SerializeField] private TextMeshProUGUI pointsText;
    [SerializeField] private TextMeshProUGUI multiText;
    [SerializeField] private TextMeshProUGUI tokensText;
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


    public void SetPlay(float points, float newMulti, float newTokens)
    {
        currPoints += points;
        pointsText.text = "" + currPoints;
        multiText.text = "" + newMulti + multi;
        tokensText.text = "" + newTokens + tokens;

    }
    public void UnsetPlay()
    {
        multiText.text = "" + multi;
        tokensText.text = "" + tokens;

    }

    public bool TargetAchieved()
    {
        if (currPoints < BlindManager.instance.GetTarget())
            return false;
        else
            return true;


    }


}
