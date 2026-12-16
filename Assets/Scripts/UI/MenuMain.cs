using UnityEngine;
using UnityEngine.UI;

public class MenuMain : MonoBehaviour, IStartableMenu
{

    [SerializeField] private GameObject menu;
    [SerializeField] private Button playBut;
    [SerializeField] private Button OptBut;
    [SerializeField] private Button QuitBut;


    void Start()
    {
        playBut.onClick.AddListener(Play);
        OptBut.onClick.AddListener(Options);
        QuitBut.onClick.AddListener(Quit);


    }

    void IStartableMenu.StartMenu()
    {
        menu.SetActive(true);

    }
    void IStartableMenu.ExitMenu()
    {
        menu.SetActive(false);
    }

    void Play()
    {
        GameManager.instance.StartGame();

    }
    void Options()
    {


    }
    void Quit()
    {
        Application.Quit();

    }

}
