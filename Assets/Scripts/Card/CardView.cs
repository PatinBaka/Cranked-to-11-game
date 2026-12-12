
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using System.Linq;

public class CardView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer cardSr;
    [SerializeField] private SpriteRenderer backSr;
    [SerializeField] private SpriteRenderer suitSr1;
    [SerializeField] private SpriteRenderer suitSr2;
    [SerializeField] private TextMeshPro textNumb1;
    [SerializeField] private TextMeshPro textNumb2;
    [SerializeField] private SortingGroup group;
    [SerializeField] private SpriteRenderer[] suitImgs;
    public Card card { get; private set; }
    float speed = 30f;
    float minDist = 0.05f;

    public void SetCard(Card newCard)
    {
        suitSr1.sprite = newCard.suit.sprite;
        suitSr1.color = newCard.suit.color;
        suitSr2.sprite = newCard.suit.sprite;
        suitSr2.color = newCard.suit.color;
        textNumb1.text = newCard.simbol;
        textNumb2.text = newCard.simbol;
        textNumb1.color = newCard.suit.color;
        textNumb2.color = newCard.suit.color;

        if (newCard.suitPositions.Length > 0)
            for (int i = 0; i < suitImgs.Length; i++)
            {

                if (newCard.suitPositions.Contains(i))
                {
                    suitImgs[i].sprite = newCard.suit.sprite;
                    suitImgs[i].color = newCard.suit.color;
                    suitImgs[i].enabled = true;
                }
                else
                {
                    suitImgs[i].enabled = false;
                }


            }

        card = newCard;


    }

    public void TurnFace(bool up)
    {
        backSr.enabled = !up;

    }
    public void Override(int i)
    {
        group.sortingOrder = i;

    }

    public bool Move(Vector2 target)
    {
        Vector2 curr = transform.position;

        if (Vector2.Distance(curr, target) <= minDist)
        {
            transform.position = target;
            return false;
        }
        transform.position = Vector2.MoveTowards(curr, target, speed * Time.deltaTime);
        return true;


    }

}
