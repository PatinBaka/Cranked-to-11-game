using System;
using UnityEngine;

public class GSManager : MonoBehaviour
{
    public static GSManager instance { get; private set; }
    public static Action OnGameStart;

    void Awake()
    {
        instance = this;
    }

    void StartGame()
    {

        OnGameStart?.Invoke();

    }



}
