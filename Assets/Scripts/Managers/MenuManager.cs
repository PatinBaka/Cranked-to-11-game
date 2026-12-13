using System;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager instance { get; private set; }

    [SerializeField] private GameObject[] menusObj;
    List<IStartableMenu> menus = new List<IStartableMenu>();

    void Awake()
    {
        instance = this;

        for (int i = 0; i < menusObj.Length; i++)
        {
            menus.Add(menusObj[i].GetComponent<IStartableMenu>());
        }

        ChangeMenu(menus[0]);

    }


    public void DisableMenus()
    {
        for (int i = 0; i < menus.Count; i++)
        {
            menus[i].ExitMenu();

        }
        Time.timeScale = 1;
    }
    public void ChangeMenu(IStartableMenu m)
    {
        for (int i = 0; i < menus.Count; i++)
        {
            if (menus[i] == m)
                m.StartMenu();
            else
                menus[i].ExitMenu();

        }
        Time.timeScale = 0;

    }

}
