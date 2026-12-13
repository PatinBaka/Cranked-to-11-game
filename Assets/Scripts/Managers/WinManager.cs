using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinManager : MonoBehaviour
{

    public static WinManager instance { get; private set; }
    [SerializeField] private GameObject panel;
    [SerializeField] private Button butLobby;
    [SerializeField] private TextMeshProUGUI textRounds;
    [SerializeField] private MenuMain mainMenu;

    void Awake()
    {
        instance = this;
        butLobby.onClick.AddListener(GoToLobby);

    }

    public void SetPanel(bool enable)
    {
        panel.SetActive(enable);

    }

    void GoToLobby()
    {
        GameManager.instance.ChangeState(null);
        MenuManager.instance.ChangeMenu(mainMenu);

    }

}
