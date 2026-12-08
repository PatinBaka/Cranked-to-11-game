using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayManager : MonoBehaviour
{
    public static PlayManager instance { get; private set; }
    [SerializeField] private Rules rules;
    List<Play> plays = new List<Play>();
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
        plays.Add(AddPlay());
        selectedPlay = plays.FirstOrDefault();

        for (int i = 0; i < plays.Count; i++)
        {
            plays[i].SetPlay(rules.suits[Random.Range(0, rules.suits.Length)]);

        }

    }

    public Play AddPlay()
    {

        Play newPlay = Instantiate(playPrefab, pContainer.transform);
        plays.Add(newPlay);

        return newPlay;
    }


    public void SelectAPlay(Play play)
    {
        selectedPlay = play;

    }

}
