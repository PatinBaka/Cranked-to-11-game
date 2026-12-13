using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }
    private GameState currState;
    public static Action OnGameStart;
    public static Action<Blind> OnBlindStart;
    public static Action<bool> OnEnablePlay;
    public static Action<bool> OnEnableDiscard;

    [SerializeField] private MenuMain menuMain;
    public BoxValue boxValPrefab;
    public Rules rules;
    public PlayerData playerData;
    bool hasStarted;
    SFXManager sfx;
    List<Button> buttons;
    List<Button> gameButtons = new List<Button>();

    void Awake()
    {
        instance = this;

    }
    void Start()
    {
        sfx = SFXManager.instance;
        buttons = FindObjectsByType<Button>().ToList();
        for (int i = 0; i < buttons.Count; i++)
        {
            if (buttons[i].gameObject.CompareTag("GameButton"))
            {
                gameButtons.Add(buttons[i]);
                buttons[i].onClick.AddListener(clickedGameButton);
                buttons.RemoveAt(i);
                i--;
            }
            else
                buttons[i].onClick.AddListener(clickedButton);

        }


    }

    public void StartGame()
    {

        if (playerData != null) Destroy(playerData);
        playerData = Instantiate(rules.startPlayerData);
        for (int i = 0; i < rules.suits.Length; i++)
        {
            playerData.SuitMults.Add(rules.suits[i], rules.suits[i].multi);
        }

        EnablePlay(false);
        MenuManager.instance.DisableMenus();
        ChangeState(new StartBlind(this));
        hasStarted = true;
        OnGameStart?.Invoke();

    }
    public void BlindStarted()
    {
        sfx.PlaySound(rules.audioData.nextBlind
        [UnityEngine.Random.Range(0, rules.audioData.nextBlind.Length)], 1f);
        OnBlindStart?.Invoke(BlindManager.instance.GetBlind());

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
        if (newState != null)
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

    void clickedButton()
    {
        AudioClip clip = rules.audioData.click[UnityEngine.Random.Range(0, rules.audioData.click.Length)];
        sfx.PlaySound(clip, 1f);
    }
    void clickedGameButton()
    {
        AudioClip clip = rules.audioData.clickGame[UnityEngine.Random.Range(0, rules.audioData.clickGame.Length)];
        sfx.PlaySound(clip, 1f);
    }
}
