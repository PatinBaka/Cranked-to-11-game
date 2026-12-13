using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudManager : MonoBehaviour
{
    public static HudManager instance { get; private set; }
    PointManager pointManager;
    BlindManager blindManager;
    public Button playButton;
    public Button discardButton;
    public TextMeshProUGUI pointsText;
    [SerializeField] private TextMeshProUGUI percentText;
    [SerializeField] private GameObject fire;
    [SerializeField] private TextMeshProUGUI multiText;
    [SerializeField] private TextMeshProUGUI tokensText;

    [SerializeField] private TextMeshProUGUI handsLeftText;
    [SerializeField] private TextMeshProUGUI discardsText;

    [SerializeField] private Image targetImg;
    [SerializeField] private TextMeshProUGUI targetText;


    void Awake()
    {
        instance = this;
        playButton.onClick.AddListener(PlayHand);
        discardButton.onClick.AddListener(DiscardHand);
    }
    void Start()
    {
        blindManager = BlindManager.instance;
        pointManager = PointManager.instance;
    }
    void OnEnable()
    {
        GameManager.OnBlindStart += UpdateBlind;
        GameManager.OnEnablePlay += EnablePlay;
        GameManager.OnEnableDiscard += EnableDiscard;

    }
    void OnDisable()
    {
        GameManager.OnBlindStart -= UpdateBlind;
        GameManager.OnEnablePlay -= EnablePlay;
        GameManager.OnEnableDiscard -= EnableDiscard;

    }

    public void UpdateBlind(Blind newBlind)
    {
        UnsetPlay();
        targetImg.sprite = newBlind.icon;
        targetText.text = newBlind.target.ToString();

        pointsText.text = pointManager.currPoints.ToString();

    }

    void PlayHand()
    {
        HandManager.instance.PlayHand();

    }
    void DiscardHand()
    {
        HandManager.instance.DiscardyHand();

    }

    void EnablePlay(bool enable)
    {
        playButton.interactable = enable;
    }
    void EnableDiscard(bool enable)
    {
        discardButton.interactable = enable;
    }

    void Update()
    {
        UpdatePlaysLeft();
    }

    void UpdatePlaysLeft()
    {
        handsLeftText.text = blindManager.GetHandsLeft();
        discardsText.text = blindManager.GetDiscardsLeft();

    }

    public void SetPlay(float points, float newMulti, float newTokens, float perc, bool enableFire = false)
    {
        float sMult = newMulti + pointManager.multi;
        float sTokens = newTokens + pointManager.tokens;
        percentText.text = perc + "%";
        fire.SetActive(enableFire);
        pointManager.currPoints += points;
        pointsText.text = pointManager.currPoints.ToString();
        multiText.text = sMult.ToString();
        tokensText.text = sTokens.ToString();


    }
    public void UnsetPlay()
    {
        percentText.text = "-";
        fire.SetActive(false);
        multiText.text = "" + pointManager.multi;
        tokensText.text = "" + pointManager.tokens;


    }

}
