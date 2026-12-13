using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoseManager : MonoBehaviour
{
    public static LoseManager instance { get; private set; }
    [SerializeField] private GameObject panel;
    [SerializeField] private Button butRetry;
    [SerializeField] private Button butLobby;
    [SerializeField] private TextMeshProUGUI textRounds;
    [SerializeField] private MenuMain mainMenu;


    void Awake()
    {
        instance = this;
        butRetry.onClick.AddListener(Retry);
        butLobby.onClick.AddListener(GoToLobby);

    }

    void OnEnable()
    {
        GameManager.OnBlindStart += updateRound;
    }
    void OnDisable()
    {
        GameManager.OnBlindStart -= updateRound;
    }

    void updateRound(Blind blind)
    {
        textRounds.text = "Round: " + BlindManager.instance.IndexOfBlind(blind);

    }

    public void SetPanel(bool enable)
    {
        panel.SetActive(enable);

    }

    void Retry()
    {
        GameManager.instance.StartGame();

    }
    void GoToLobby()
    {
        MenuManager.instance.ChangeMenu(mainMenu);

    }


}
