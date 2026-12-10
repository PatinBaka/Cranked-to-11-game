using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class CardView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer cardSr;
    [SerializeField] private SpriteRenderer backSr;
    [SerializeField] private SpriteRenderer suitSr;
    [SerializeField] private TextMeshPro textNumb1;
    [SerializeField] private TextMeshPro textNumb2;
    [SerializeField] private SortingGroup group;
    [SerializeField] private Rigidbody2D rb;
    public Card card { get; private set; }
    float speed = 30f;
    float minDist = 0.05f;

    public void SetCard(Card newCard)
    {
        suitSr.sprite = newCard.suit.sprite;
        suitSr.color = newCard.suit.color;
        textNumb1.text = newCard.simbol;
        textNumb2.text = newCard.simbol;
        textNumb1.color = newCard.suit.color;
        textNumb2.color = newCard.suit.color;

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
