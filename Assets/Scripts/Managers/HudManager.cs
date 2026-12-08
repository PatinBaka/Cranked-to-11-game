using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudManager : MonoBehaviour
{
    public static HudManager instance { get; private set; }

    public Button playButton;
    [SerializeField] private TextMeshProUGUI pointsText;
    [SerializeField] private TextMeshProUGUI cashText;


    void Awake()
    {
        instance = this;
        playButton.onClick.AddListener(PlayHand);
    }
    void OnEnable()
    {
        GameManager.OnEnablePlay += EnablePlay;
    }
    void OnDisable()
    {
        GameManager.OnEnablePlay -= EnablePlay;
    }

    void PlayHand()
    {
        HandManager.instance.PlayHand();

    }

    void EnablePlay(bool enable)
    {
        playButton.interactable = enable;
    }

}
