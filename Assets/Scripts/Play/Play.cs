using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Play : MonoBehaviour
{
    DiscardManager discardManager;

    [SerializeField] private CardView cardShow;
    [SerializeField] private RectTransform cardsPoint;
    public RectTransform boxPosition;

    List<CardView> cards = new List<CardView>();

    float space = 0.7f;
    Coroutine setCoroutine;
    bool availeble;

    public void SetPlay(Suit newSuit)
    {
        if (setCoroutine != null) StopCoroutine(setCoroutine);
        setCoroutine = StartCoroutine(AnimSetPlay(newSuit));

    }
    public void ResetPlay(Suit newSuit)
    {
        if (setCoroutine != null) StopCoroutine(setCoroutine);
        setCoroutine = StartCoroutine(AnimSetPlay(newSuit));

    }
    public bool IsAvaileble()
    {
        return availeble;
    }

    IEnumerator AnimSetPlay(Suit newSuit)
    {
        if (discardManager == null)
            discardManager = DiscardManager.instance;

        cardShow.TurnFace(false);
        EnableInteract(false);

        Vector2 pos = discardManager.transform.position;
        discardManager.Discard(new List<CardView>(cards), false);
        List<CardView> arrived = new List<CardView>();

        if (cards.Count > 0)
            while (arrived.Count < cards.Count)
            {
                for (int i = 0; i < cards.Count; i++)
                {
                    if (!arrived.Contains(cards[i]))
                        if (!cards[i].Move(pos))
                            arrived.Add(cards[i]);
                }
                yield return null;
            }
        cards.Clear();

        Card card = new Card();
        card.suit = newSuit;
        card.simbol = PlayManager.instance.rules.Numb + "";
        card.value = 0;

        cardShow.SetCard(card);
        yield return new WaitForSeconds(2f);

        cardShow.TurnFace(true);
        EnableInteract(true);

    }

    public List<Vector2> SendCards(List<CardView> newCards)
    {
        cards = newCards;

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)cardsPoint.parent.parent);
        Vector3 wPos = cardsPoint.position;

        List<Vector2> newPositions = new List<Vector2>();

        for (int i = 0; i < newCards.Count; i++)
        {
            Vector2 pos = new Vector2(wPos.x + (space * i), wPos.y);
            newPositions.Add(pos);

        }
        availeble = false;
        return newPositions;

    }


    public void EnableInteract(bool enable)
    {
        availeble = enable;
    }


}
