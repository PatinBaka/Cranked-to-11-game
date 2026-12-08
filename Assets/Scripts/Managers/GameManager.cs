using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }
    private GameState currState;
    public static Action OnGameStart;
    public static Action<bool> OnEnablePlay;
    int handsPlayed = 0;
    public Rules rules;
    bool hasStarted;

    void Awake()
    {
        instance = this;
    }

    public void StartGame()
    {

        MenuManager.instance.DisableMenus();

        ChangeState(new Shuffle(this));
        hasStarted = true;

        OnGameStart?.Invoke();

    }

    public void Update()
    {


        if (currState != null && hasStarted)
            currState.Update();

    }
    public void FixedUpdate()
    {


        if (currState != null && hasStarted)
            currState.FixedUpdate();

    }

    public void ChangeState(GameState newState)
    {
        if (currState != null)
            currState.Exit();

        currState = newState;
        currState.Enter();

    }
    public bool AddPlayHand()
    {
        if (handsPlayed >= rules.maxPlayHands) return false;

        handsPlayed++;
        return true;
    }
    public bool CanPlayHand()
    {
        if (handsPlayed >= rules.maxPlayHands) return false;

        return true;
    }

    public void EnablePlay(bool enable)
    {
        OnEnablePlay?.Invoke(enable);

    }

}
