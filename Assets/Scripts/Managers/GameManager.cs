using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }
    private GameState currState;
    public static Action OnGameStart;
    public static Action<bool> OnEnablePlay;
    public static Action<bool> OnEnableDiscard;

    [SerializeField] private MenuMain menuMain;
    public BoxValue boxValPrefab;
    public Rules rules;
    bool hasStarted;

    void Awake()
    {
        instance = this;

    }

    public void StartGame()
    {

        MenuManager.instance.DisableMenus();
        ChangeState(new StartBlind(this));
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


    public void EnablePlay(bool enable)
    {
        OnEnablePlay?.Invoke(enable);

    }
    public void EnableDiscard(bool enable)
    {
        OnEnableDiscard?.Invoke(enable);

    }

    public void CriarValueBox(Sprite icon, string text, Vector2 pos)
    {
        BoxValue box = Instantiate(boxValPrefab, pos, Quaternion.identity);
        box.SetLabel(icon, text);
    }

}
