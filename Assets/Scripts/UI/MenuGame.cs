using UnityEngine;
using UnityEngine.UI;

public class MenuGame : MonoBehaviour, IStartableMenu
{

    [SerializeField] private GameObject menu;
    [SerializeField] private Button resumeBut;
    [SerializeField] private Button OptBut;


    void Start()
    {
        resumeBut.onClick.AddListener(Resume);
        OptBut.onClick.AddListener(Options);


    }

    void IStartableMenu.StartMenu()
    {
        menu.SetActive(true);

    }
    void IStartableMenu.ExitMenu()
    {
        menu.SetActive(false);
    }

    void Resume()
    {
        MenuManager.instance.DisableMenus();

    }
    void Options()
    {


    }

}
