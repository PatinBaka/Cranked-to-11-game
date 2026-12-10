using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayManager : MonoBehaviour
{
    public static PlayManager instance { get; private set; }
    public Rules rules;
    Play play;
    public Play selectedPlay;
    [SerializeField] private GameObject pContainer;
    [SerializeField] private Play playPrefab;


    void Awake()
    {
        instance = this;
    }
    void OnEnable()
    {
        GameManager.OnGameStart += OnStart;
    }
    void OnDisable()
    {
        GameManager.OnGameStart -= OnStart;
    }

    private void OnStart()
    {
        AddPlay();
        selectedPlay.SetPlay(rules.suits[Random.Range(0, rules.suits.Length)]);



    }

    public void AddPlay()
    {
        if (selectedPlay != null) return;

        Play newPlay = Instantiate(playPrefab, pContainer.transform);
        selectedPlay = newPlay;


    }
    public void VerifyPlays()
    {
        if (!selectedPlay.IsAvaileble())
            selectedPlay.ResetPlay(rules.suits[Random.Range(0, rules.suits.Length)]);

    }


}
