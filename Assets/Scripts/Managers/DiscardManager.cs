using System.Collections.Generic;
using UnityEngine;

public class DiscardManager : MonoBehaviour
{
    public static DiscardManager instance { get; private set; }
    List<CardView> cards = new List<CardView>();

    void Awake()
    {
        instance = this;
    }

    public void Discard(List<CardView> newDiscards, bool count)
    {
        if (count)
            BlindManager.instance.AddDiscard();
        for (int i = 0; i < newDiscards.Count; i++)
            cards.Add(newDiscards[i]);

    }

    public List<CardView> GetDiscards(bool clear)
    {
        List<CardView> cardsToSend = new List<CardView>(cards);
        if (clear) cards.Clear();
        return cardsToSend;
    }


}
