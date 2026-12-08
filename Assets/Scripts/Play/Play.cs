using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Play : MonoBehaviour
{
    [SerializeField] private Image img;
    [SerializeField] private Button button;
    [SerializeField] private CardView cardShow;
    [SerializeField] private RectTransform cardsPoint;

    List<CardView> cards = new List<CardView>();

    float space = 0.7f;
    private bool canInteract;
    Color onColor = Color.white;
    Color offColor = Color.gray4;

    void Awake()
    {
        button.onClick.AddListener(SelectPlay);
    }

    public void SetPlay(Suit newSuit)
    {
        Card card = new Card();
        card.suit = newSuit;
        card.simbol = "21";
        card.value = 0;

        cardShow.SetCard(card);
        cardShow.TurnFace(true);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(SelectPlay);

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

        return newPositions;

    }

    void SelectPlay()
    {
        PlayManager.instance.SelectAPlay(this);

    }

    public void EnableInteract(bool enable)
    {
        canInteract = enable;

        if (enable)
            img.color = onColor;
        else
            img.color = offColor;

    }


}
